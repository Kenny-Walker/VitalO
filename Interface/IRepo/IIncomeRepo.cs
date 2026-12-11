using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface IIncomeRepo : IGenericRepo<Income>
    {
        Task<IList<Income>> GetIncomes();
        Task<IList<Income>> GetStoreIncomes(int StoreId);
        Task<Income> GetIncomeToday(int ProductId);
    }
}
