using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IOrderService
    {
        Task<BaseResponse> CreateOrder(CreateOrderDto createOrder);
        Task<BaseResponse> UpdateOrder(UpdateOrderDto updateOrder);
        Task<OrderResponse> GetOrders(int StoreId);
        Task<OrderResponse> GetUserOrders(int UserId);
        Task<OrderResponse> GetAllOrders();
        Task<BaseResponse> ClearOrder(string QRCode);
    }
    public interface IOrderOTCService
    {
        Task<BaseResponse> PlaceOrder(CreateOrderOTCDto createOrderOTC);
        Task<OrderOTCResponse> GetOrdersOTC(int StoreId);
        Task<OrderOTCResponse> GetAllOrdersOTC();
    }
}
