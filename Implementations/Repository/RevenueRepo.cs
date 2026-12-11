using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class RevenueRepo : GenericRepo<Revenue>, IRevenueRepo
    {
        public RevenueRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Revenue> GetDatedRevenue(DateOnly CheckDate)
        {
            return await _Context.Revenues.FirstOrDefaultAsync(x => x.Date == CheckDate);
        }

        public async Task<IList<Revenue>> GetRevenues()
        {
            return await _Context.Revenues.OrderByDescending(x => x.Date).ToListAsync();
        }
    }
}
