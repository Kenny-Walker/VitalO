using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IOrderRepo : IGenericRepo<Order>
    {
        Task<Order> GetOrder(int Id);
        Task<Order> GetQROrder(string QRCode);
        Task<IList<Order>> GetUserOrders(int UserId);
        Task<IList<Order>> GetStoreOrders(int StoreId);
        Task<IList<Order>> GetOrders();
    }
    public interface IOrderOTCRepo : IGenericRepo<OrderOTC>
    {
        Task<OrderOTC> GetOrderOTC(int Id);
        Task<IList<OrderOTC>> GetStoreOrders(int StoreId);
        Task<IList<OrderOTC>> GetOrders();
    }
}
