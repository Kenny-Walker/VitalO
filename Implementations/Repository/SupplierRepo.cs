using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class SupplierRepo : GenericRepo<Supplier>, ISupplierRepo
    {
        public SupplierRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Supplier>> GetStoreSuppliers(int StoreId)
        {
            return await _Context.Suppliers.Include(x => x.StoreSuppliers).ThenInclude(r => r.Store).OrderByDescending(e => e.StoreSuppliers.Where(t=> t.Store.Id == StoreId)).ToListAsync();
        }

        public async Task<Supplier> GetSupplier(int Id)
        {
            return await _Context.Suppliers.Include(x => x.StoreSuppliers).ThenInclude(r => r.Store).FirstOrDefaultAsync(r => r.Id == Id);
        }

        public async Task<IList<Supplier>> GetSuppliers()
        {
            return await _Context.Suppliers.Include(x => x.StoreSuppliers).ThenInclude(r => r.Store).OrderBy(q => q.SupplierName).ToListAsync();
        }
    }
}
