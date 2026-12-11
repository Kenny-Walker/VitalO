using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface IRevenueRepo : IGenericRepo<Revenue>
    {
        Task<Revenue> GetDatedRevenue(DateOnly CheckDate);
        Task<IList<Revenue>> GetRevenues();
    }
}
