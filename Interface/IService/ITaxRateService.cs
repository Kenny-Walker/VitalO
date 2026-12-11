using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITaxRateService
    {
        Task<BaseResponse> CreateTaxRate(CreateTaxRateDto createTax);
        Task<BaseResponse> UpdateTaxRate(UpdateTaxRateDto updateTaxRate);
        Task<BaseResponse> SetTaxRate(SetTaxRateDto setTaxRate);
        Task<TaxRateResponse> GetTaxRates();
    }
}
