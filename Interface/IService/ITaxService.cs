using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITaxService
    {
        Task<BaseResponse> FileTaxes();
        Task<TaxResponse> GetTaxes();
    }
}
