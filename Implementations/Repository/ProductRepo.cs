using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class ProductRepo : GenericRepo<Product>, IProductRepo
    {
        public ProductRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<IList<Product>> GetAllProducts()
        {
            return await _Context.Products.Include(x => x.Store).OrderByDescending(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<IList<Product>> GetAllProductsByStoreId(int StoreId)
        {
            return await _Context.Products.Include(x => x.Store).OrderByDescending(x => x.IsDeleted == false && x.StoreId == StoreId).ToListAsync();
        }

        public async Task<Product> GetProduct(int Id)
        {
            return await _Context.Products.Include(x => x.Store).FirstOrDefaultAsync(x => x.IsDeleted == false && x.Id == Id);
        }
    }
}
