using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface IPAYERepo : IGenericRepo<PAYE>
    {
        Task<PAYE> GetPAYE(int Id);
        Task<IList<PAYE>> GetPAYEs();
    }
}
