using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IOwnerRepo : IGenericRepo<Owner>
    {
        Task<Owner> GetOwner(int id);
        Task<IList<Owner>> GetAllOwners();
        Task<Owner> GetOwnerByUserId(int UserId);
    }
}
