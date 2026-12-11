using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IMetricService
    {
        Task<BaseResponse> AddMetric(AddMetricDto addMetric);
        Task<MetricResponse> GetUserMetrics(int UserId);
        Task<MetricResponse> GetAllMetrics();
    }
}
