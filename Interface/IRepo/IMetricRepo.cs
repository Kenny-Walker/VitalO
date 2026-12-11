using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IMetricRepo : IGenericRepo<Metric>
    {
        Task<IList<Metric>> GetUserMetrics(int UserId);
        Task<IList<Metric>> GetMetrics();
    }
}
