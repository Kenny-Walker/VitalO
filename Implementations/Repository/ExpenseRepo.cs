using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class ExpenseRepo : GenericRepo<Expense>, IExpenseRepo
    {
        public ExpenseRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Expense>> GetExpenses()
        {
            return await _Context.Expenses.Include(x => x.Store).Include(x => x.Supplier).OrderByDescending(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<IList<Expense>> GetStoreExpenses(int StoreId)
        {
            return await _Context.Expenses.Include(x => x.Store).Include(x => x.Supplier).OrderByDescending(x => x.IsDeleted == false && x.StoreId == StoreId).ToListAsync();
        }
    }
}
