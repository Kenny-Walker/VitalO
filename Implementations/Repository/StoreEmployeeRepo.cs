using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class StoreEmployeeRepo : GenericRepo<StoreEmployee>, IStoreEmployeeRepo
    {
        public StoreEmployeeRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<StoreEmployee>> GetStoreEmployee(int StoreId)
        {
            return await _Context.StoreEmployees.Include(x => x.Employee).ThenInclude(s => s.User).OrderByDescending(t => t.StoreId == StoreId).ToListAsync();
        }
    }
}
