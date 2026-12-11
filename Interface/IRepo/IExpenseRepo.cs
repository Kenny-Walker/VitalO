using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface IExpenseRepo : IGenericRepo<Expense>
    {
        Task<IList<Expense>> GetExpenses();
        Task<IList<Expense>> GetStoreExpenses(int StoreId);
    }
}
