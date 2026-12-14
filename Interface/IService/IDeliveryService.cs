using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IDeliveryService
    {
        Task<BaseResponse> CreateDelivery(CreateDeliveryDto createDelivery);
        Task<BaseResponse> UpdateDeliveryLocation(UpdateDeliveryDto updateDelivery);
        Task<BaseResponse> CancelDelivery(int Id);
        Task<BaseResponse> ClearDelivery(int Id);
        Task<DeliveryResponse> GetStoreDeliveries(int StoreId);
        Task<DeliveryResponse> GetDeliveries();
    }
}
