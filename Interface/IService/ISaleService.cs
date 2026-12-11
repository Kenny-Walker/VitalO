using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ISaleService
    {
        Task<SaleResponse> GetSales();
    }
}
