using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class OrderProductRepo : GenericRepo<OrderProduct>, IOrderProductRepo
    {
    }
    public class OrderOTCProductRepo : GenericRepo<OrderOTCProduct>, IOrderOTCProductRepo
    {
    }
}
