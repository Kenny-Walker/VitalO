using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IStoreService
    {
        Task<BaseResponse> CreateStore(CreateStoreDto createStore);
        Task<StoreResponse> GetStores();
        Task<BaseResponse> UpdateStore(UpdateStoreDto updateStore);
        Task<StoreResponse> GetStore(int StoreId);
        Task<StoreResponse> GetStoreLocation(decimal Latitude, decimal Longitude);
        Task<BaseResponse> AssignManager(AssignManagerDto assignManager);
        Task<BaseResponse> UpdateStoreLocation(AddStoreLocationDto storeLocation);
        Task<BaseResponse> DeleteStore(int Id);
        
    }
}
