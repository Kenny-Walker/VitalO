using VitalO.Entities;
using VitalO.Entities.Enums;

namespace VitalO.Interface.IRepo
{
    public interface IStoreRepo : IGenericRepo<Store>
    {
        Task<Store> GetStoreById(int Id);
        Task<IList<Store>> GetAllStores();
    }
}
