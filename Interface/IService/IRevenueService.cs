using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IRevenueService
    {
        Task<BaseResponse> CreateRevenue();
        Task<RevenueResponse> GetRevenues();
    }
}
