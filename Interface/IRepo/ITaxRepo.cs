using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface ITaxRepo : IGenericRepo<Tax>
    {
        Task<IList<Tax>> GetTaxes();
    }
}
