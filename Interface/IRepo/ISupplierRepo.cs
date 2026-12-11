using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface ISupplierRepo : IGenericRepo<Supplier>
    {
        Task<Supplier> GetSupplier(int Id);
        Task<IList<Supplier>> GetSuppliers();
        Task<IList<Supplier>> GetStoreSuppliers(int StoreId);
    }
}
