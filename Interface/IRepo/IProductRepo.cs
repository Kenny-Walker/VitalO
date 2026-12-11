using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IProductRepo : IGenericRepo<Product>
    {
        Task<IList<Product>> GetAllProductsByStoreId(int StoreId);
        Task<IList<Product>> GetAllProducts();
        Task<Product> GetProduct(int Id);
    }
}
