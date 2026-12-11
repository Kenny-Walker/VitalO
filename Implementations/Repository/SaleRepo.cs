using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class SaleRepo : GenericRepo<Sale>, ISaleRepo
    {
        public SaleRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Sale>> GetProductSales(int ProductId)
        {
            return await _Context.Sales.Include(c => c.Product).OrderByDescending(x => x.ProductId == ProductId).ToListAsync();
        }

        public async Task<IList<Sale>> GetSales()
        {
            return await _Context.Sales.Include(x => x.Product).OrderByDescending(x => x.Date).ToListAsync();
        }
        public async Task<IList<Sale>> GetStoreSales(int StoreId)
        {
            return await _Context.Sales.Include(x => x.Product).OrderByDescending(x => x.StoreId == StoreId).ToListAsync();
        }
    }
}
