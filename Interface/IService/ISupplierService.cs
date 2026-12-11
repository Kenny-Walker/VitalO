using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ISupplierService
    {
        Task<BaseResponse> AddSupplier(AddSupplierDto addSupplier);
        Task<BaseResponse> AssignStoreSupplier(AddStoreSupplierDto assignStoreSupplier);
        Task<SupplierResponse> GetStoreSuppliers(int StoreId);
        Task<SupplierResponse> GetSuppliers();
    }
}
