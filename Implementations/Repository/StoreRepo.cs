using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class StoreRepo : GenericRepo<Store>, IStoreRepo
    {
        public StoreRepo(VitalOContext Context) 
        { 
            _Context= Context;
        }

        public async Task<IList<Store>> GetAllStores()
        {
            return await _Context.Stores.Include(x => x.Product).Include(s => s.Manager).ThenInclude(i => i.User).Include(e => e.StoreEmployees).ThenInclude(q => q.Employee).ThenInclude(a => a.User).Include(f => f.StoreSuppliers).ThenInclude(m => m.Supplier).OrderByDescending(x => x.StoreName).ToListAsync();
        }

        public async Task<Store> GetStoreById(int Id)
        {
            return await _Context.Stores.Include(x => x.Product).Include(s => s.Manager).ThenInclude(i => i.User).Include(e => e.StoreEmployees).ThenInclude(q => q.Employee).ThenInclude(a => a.User).Include(f => f.StoreSuppliers).ThenInclude(m => m.Supplier).FirstOrDefaultAsync(x => x.Id == Id);
        }
    }
}
