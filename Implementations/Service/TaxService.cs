using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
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
            var (startDate, endDate, quarter) = GetQuarterRange(globalToday);

            var incomeList = await _incomeRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate);
            var expenseList =(await _expenseRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate));
            var taxRate = await _taxRateRepo.CurrentTaxRate(true);

            if (taxRate == null)
            {
                return new BaseResponse
                {
                    Message = "Failed to File Taxes",
                    Success = false
                };
            }

            double calcIncome = 0d;
            double calcExpenses = 0d;
            foreach (var item in incomeList)
            {
                calcIncome += item.IncomeMonth;
            }            
            foreach (var item in expenseList)
            {
                calcExpenses += item.ExpenseToday;
            }

            double? cgt = (taxRate.CGT / 100d) * calcIncome;
            double? cit = (taxRate.CIT / 100d) * calcIncome;
            double? dl = (taxRate.DL / 100) * calcIncome;
            double? vat = (taxRate.VAT / 100d) * calcIncome;
            double? wht = (taxRate.WHT / 100d) * calcIncome;
            double? totalTax = cgt + cit + dl + vat + wht;

            var tax = new Tax
            {
                Quarter = quarter,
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
                Message = $"Taxes filed successfully for {quarter} ({startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}).",
                Success = true
            };
        }

        private static (DateOnly StartDate, DateOnly EndDate, string Quarter) GetQuarterRange(DateOnly date)
        {
            int year = date.Year;
            (int startMonth, int endMonth, string quarter) = ((date.Month - 1) / 3) switch
            {
                0 => (1, 3, "Q1"),
                1 => (4, 6, "Q2"),
                2 => (7, 9, "Q3"),
                _ => (10, 12, "Q4")
            };

            var startDate = new DateOnly(year, startMonth, 1);
            int lastDay = DateTime.DaysInMonth(year, endMonth);
            var endDate = new DateOnly(year, endMonth, lastDay);

            return (startDate, endDate, quarter);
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