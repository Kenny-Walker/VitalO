using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IBioDataRepo : IGenericRepo<BioData>
    {
        Task<IList<BioData>> GetUserBioData(int UserId);
        Task<IList<BioData>> GetBioData();
    }
}
