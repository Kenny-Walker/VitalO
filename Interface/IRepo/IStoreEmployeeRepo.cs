using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IStoreEmployeeRepo : IGenericRepo<StoreEmployee>
    {
        Task<IList<StoreEmployee>> GetStoreEmployee(int StoreId);
    }
}
