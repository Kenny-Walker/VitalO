using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class MetricRepo : GenericRepo<Metric>, IMetricRepo
    {
        public MetricRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Metric>> GetMetrics()
        {
            return await _Context.Metrics.Include(x => x.User).ToListAsync();
        }

        public async Task<IList<Metric>> GetUserMetrics(int UserId)
        {
            return await _Context.Metrics.Include(c => c.User).OrderByDescending(x => x.UserId).ToListAsync();
        }
    }
}
