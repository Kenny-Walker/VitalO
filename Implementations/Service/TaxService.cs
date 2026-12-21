using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TaxService : ITaxService
    {
        ITaxRepo _taxRepo;
        IExpenseRepo _expenseRepo;
        IIncomeRepo _incomeRepo;
        ITaxRateRepo _taxRateRepo;
        public TaxService(ITaxRepo taxRepo, IExpenseRepo expenseRepo, IIncomeRepo incomeRepo, ITaxRateRepo taxRateRepo)
        {
            _taxRepo = taxRepo;
            _expenseRepo = expenseRepo;
            _incomeRepo = incomeRepo;
            _taxRateRepo = taxRateRepo;
        }
        public async Task<BaseResponse> FileTaxes()
        {
            var globalToday = DateOnly.FromDateTime(DateTime.UtcNow);
            var (startDate, endDate, periodLabel) = GetYearRange(globalToday);

            var incomeList = await _incomeRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate);
            var expenseList = await _expenseRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate);
            var taxRate = await _taxRateRepo.CurrentTaxRate(true);
            var existingTaxes = await _taxRepo.GetTaxes();

            if (incomeList == null || expenseList == null || taxRate == null || existingTaxes == null)
            {
                return new BaseResponse
                {
                    Message = "Failed to File Taxes",
                    Success = false
                };
            }

            double calcIncome = incomeList.Sum(x => x.IncomeMonth);
            double calcExpenses = expenseList.Sum(x => x.ExpenseToday);

            // Calculate taxes on net income (clamped at 0 if expenses exceed income)
            double taxableNetIncome = Math.Max(0d, calcIncome - calcExpenses);

            double? cgt = (taxRate.CGT / 100d) * taxableNetIncome;
            double? cit = (taxRate.CIT / 100d) * taxableNetIncome;
            double? dl = (taxRate.DL / 100d) * taxableNetIncome;
            double? vat = (taxRate.VAT / 100d) * taxableNetIncome;
            double? wht = (taxRate.WHT / 100d) * taxableNetIncome;
            double? totalTax = cgt + cit + dl + vat + wht;

            // Look for an existing annual tax record for this year's date range
            var existingTax = existingTaxes.FirstOrDefault(t =>
                t.StartDate == startDate && t.EndDate == endDate);

            if (existingTax != null)
            {
                existingTax.Quarter = periodLabel;
                existingTax.TaxRates = taxRate;
                existingTax.IncomeAmount = calcIncome;
                existingTax.ExpenseAmount = calcExpenses;
                existingTax.CapitalGainsTax = cgt;
                existingTax.CapitalIncomeTax = cit;
                existingTax.DevelopmentLevy = dl;
                existingTax.ValueAddedTax = vat;
                existingTax.WithholdingTax = wht;
                existingTax.TaxAmount = totalTax;

                await _taxRepo.UpdateAsync(existingTax);

                return new BaseResponse
                {
                    Message = $"Taxes updated successfully for {periodLabel} ({startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}).",
                    Success = true
                };
            }

            var tax = new Tax
            {
                Quarter = periodLabel,
                StartDate = startDate,
                EndDate = endDate,
                TaxRates = taxRate,
                IncomeAmount = calcIncome,
                ExpenseAmount = calcExpenses,
                CapitalGainsTax = cgt,
                CapitalIncomeTax = cit,
                DevelopmentLevy = dl,
                ValueAddedTax = vat,
                WithholdingTax = wht,
                TaxAmount = totalTax,
            };

            await _taxRepo.CreateAsync(tax);

            return new BaseResponse
            {
                Message = $"Taxes filed successfully for {periodLabel} ({startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}).",
                Success = true
            };
        }

        private static (DateOnly StartDate, DateOnly EndDate, string Period) GetYearRange(DateOnly date)
        {
            int year = date.Year;
            var startDate = new DateOnly(year, 1, 1);
            var endDate = new DateOnly(year, 12, 31);
            string period = $"FY{year}";

            return (startDate, endDate, period);
        }
        public async Task<TaxResponse> GetTaxes()
        {
            var tax = await _taxRepo.GetTaxes();
            if (tax == null)
            {
                return new TaxResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Taxes",
                    Success = false
                };
            }
            var taxList = new List<GetTaxDto>();
            foreach (var x in tax) taxList.Add(GetTaxDetails(x));
            return new TaxResponse
            {
                Data = taxList,
                Success = true,
                Message = "Taxes Retrieved"
            };
        }
        public GetTaxDto GetTaxDetails(Tax x)
        {
            return new GetTaxDto()
            {
                Id = x.Id,
                Quarter = x.Quarter,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IncomeAmount = x.IncomeAmount,
                ExpenseAmount = x.ExpenseAmount,
                CapitalGainsTax = x.CapitalGainsTax,
                CapitalIncomeTax = x.CapitalIncomeTax,
                DevelopmentLevy = x.DevelopmentLevy,
                ValueAddedTax = x.ValueAddedTax,
                WithholdingTax = x.WithholdingTax,
                TaxAmount = x.TaxAmount,
                Income = x.Income.Select(t => new GetIncomeDto
                {
                    Id = t.Id,
                    Date = t.Date,
                    Description = t.Description,
                    IncomeToday = t.IncomeToday,
                    IncomeMonth = t.IncomeMonth,
                    ProductId = t.ProductId,
                    Product = new GetProductDetailsDto()
                    {
                        ProductName = t.Product.ProductName,
                        ProductImage = t.Product.ProductImage,
                        Price = t.Product.Price,
                        Description = t.Product.Description,
                    }
                }).ToList(),
                Expenses = x.Expenses.Select(r => new GetExpenseDto
                {
                    Id = r.Id,
                    Date = r.Date,
                    ExpenseToday = r.ExpenseToday,
                    Description = r.Description,
                    StoreId = r.StoreId,
                    Store = new GetStoreDetailsDto()
                    {
                        StoreName = r.Store.StoreName,
                        QRCode = r.Store.QRCode
                    }
                }).ToList()
            };
        }
    }
}