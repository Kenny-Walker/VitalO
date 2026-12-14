using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IDeliveryRepo : IGenericRepo<Delivery>
    {
        Task<Delivery> GetDelivery(int Id);
        Task<IList<Delivery>> GetStoreDeliveries(int StoreId);
        Task<IList<Delivery>> GetDeliveries();
    }
}
