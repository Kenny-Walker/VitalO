using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IOrderProductRepo : IGenericRepo<OrderProduct>
    {
        Task<OrderProduct> GetOrderProduct(int OrderId, int ProductId);
    }
    public interface IOrderOTCProductRepo : IGenericRepo<OrderOTCProduct>
    {
    }
}
