using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TaxRateService : ITaxRateService
    {
        ITaxRateRepo _taxRateRepo;
        INotificationRepo _notificationRepo;
        public TaxRateService(ITaxRateRepo taxRateRepo, INotificationRepo notificationRepo)
        {
            _taxRateRepo = taxRateRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> CreateTaxRate(CreateTaxRateDto createTax)
        {
            var taxRate = new TaxRate()
            {
                Date = createTax.Date,
                CIT = createTax.CIT,
                CGT = createTax.CGT,
                DL = createTax.DL,
                WHT = createTax.WHT,
                VAT = createTax.VAT,
            };
            await _taxRateRepo.CreateAsync(taxRate);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = taxRate.Id,
                Entity = Entities.Enums.EntityType.TaxRate,
                Details = $"New Tax Rate Added on {taxRate.Date}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Supplier Added",
                Success = true
            };
        }

        public async Task<TaxRateResponse> GetTaxRates()
        {
            var taxRate = await _taxRateRepo.GetTaxRates();
            if (taxRate == null)
            {
                return new TaxRateResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Tax Rates",
                    Success = false
                };
            }
            var taxRateList = new List<GetTaxRateDto>();
            foreach (var x in taxRate) taxRateList.Add(GetTaxRateDetails(x));
            return new TaxRateResponse
            {
                Data = taxRateList,
                Success = true,
                Message = "taxRates Retrieved"
            };
        }

        public async Task<BaseResponse> SetTaxRate(SetTaxRateDto setTaxRate)
        {
            var taxRate = await _taxRateRepo.GetTaxRates();
            if(taxRate == null)
            {
                return new BaseResponse()
                {
                    Message = "Tax Rate Not Found",
                    Success = false
                };
            }
            foreach(var x in taxRate)
            {
                x.isCurrent = false;
                await _taxRateRepo.UpdateAsync(x);
            }
            var CurrentTaxRate = await _taxRateRepo.GetAsync(x => x.Id == setTaxRate.Id);
            CurrentTaxRate.isCurrent = true;
            await _taxRateRepo.UpdateAsync(CurrentTaxRate);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = CurrentTaxRate.Id,
                Entity = Entities.Enums.EntityType.TaxRate,
                Details = "Tax Rate Has Been Set"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Tax Rate Set",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateTaxRate(UpdateTaxRateDto updateTaxRate)
        {
            var taxRate = await _taxRateRepo.GetAsync(x => x.Id == updateTaxRate.Id);
            if (taxRate == null)
            {
                return new BaseResponse()
                {
                    Message = "Tax Rate Not Found",
                    Success = false
                };
            }
            taxRate.CIT = updateTaxRate.CIT;
            taxRate.CGT = updateTaxRate.CGT;
            taxRate.DL = updateTaxRate.DL;
            taxRate.WHT = updateTaxRate.WHT;
            taxRate.VAT = updateTaxRate.VAT;
            await _taxRateRepo.UpdateAsync(taxRate);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = taxRate.Id,
                Entity = Entities.Enums.EntityType.TaxRate,
                Details = "Tax Rate Has Been Updated"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Tax Rate Updated",
                Success = true
            };
        }
        public GetTaxRateDto GetTaxRateDetails(TaxRate v)
        {
            return new GetTaxRateDto()
            {
                Id = v.Id,
                isCurrent = v.isCurrent,
                DL = v.DL,
                CIT = v.CIT,
                CGT = v.CGT,
                WHT = v.WHT,
                VAT = v.VAT,
                Date = v.Date,
            };
        }
    }
}
