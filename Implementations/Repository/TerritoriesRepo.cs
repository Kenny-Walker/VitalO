using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class StateRepo : GenericRepo<State>, IStateRepo
    {
        public StateRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<State> GetState(int Id)
        {
            return await _Context.States.Include(x => x.Director).Include(x => x.Director.User).Include(x => x.Regions).ThenInclude(x => x.Stores).ThenInclude(h => h.Product).ThenInclude(z => z.Store).ThenInclude(n => n.StoreEmployees).ThenInclude(j => j.Employee).ThenInclude(p => p.User).FirstOrDefaultAsync(u => u.Id == Id);
        }

        public async Task<IList<State>> GetStates()
        {
            return await _Context.States.Include(x => x.Director).Include(x => x.Director.User).Include(x => x.Regions).ThenInclude(x => x.Stores).ThenInclude(h => h.Product).ThenInclude(z => z.Store).ThenInclude(n => n.StoreEmployees).ThenInclude(j => j.Employee).ThenInclude(p => p.User).OrderBy(b => b.StateName).ToListAsync();
        }
    }
    public class RegionRepo : GenericRepo<Region>, IRegionRepo
    {
        public RegionRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Region> GetRegion(int Id)
        {
            return await _Context.Regions.Include(x => x.Administrator).Include(y => y.Administrator.User).Include(d => d.Stores).ThenInclude(n => n.StoreEmployees).ThenInclude(j => j.Employee).ThenInclude(p => p.User).Include(l => l.Stores).ThenInclude(h => h.Product).FirstOrDefaultAsync(u => u.Id == Id);
        }

        public async Task<IList<Region>> GetRegions()
        {
            return await _Context.Regions.Include(x => x.Administrator).Include(g => g.Administrator.User).Include(d => d.Stores).ThenInclude(n => n.StoreEmployees).ThenInclude(j => j.Employee).ThenInclude(p => p.User).Include(l => l.Stores).ThenInclude(h => h.Product).OrderBy(c => c.RegionName).ToListAsync();
        }
    }
}
