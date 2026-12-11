using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class IncomeRepo : GenericRepo<Income>, IIncomeRepo
    {
        public IncomeRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Income>> GetIncomes()
        {
            return await _Context.Incomes.Include(x => x.Product).Include(e => e.Store).ToListAsync();
        }

        public async Task<Income> GetIncomeToday(int ProductId)
        {
            return await _Context.Incomes.Include(x => x.Product).Include(e => e.Store).FirstOrDefaultAsync(x => x.ProductId == ProductId && x.Date == DateOnly.FromDateTime(DateTime.Today));
        }

        public async Task<IList<Income>> GetStoreIncomes(int StoreId)
        {
            return await _Context.Incomes.Include(x => x.Product).Include(e => e.Store).OrderByDescending(w => w.StoreId == StoreId).ToListAsync();
        }
    }
}
