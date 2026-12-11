using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class AccountRepo : GenericRepo<Account>, IAccountRepo
    {
        public AccountRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public Task<Account> GetAccount(int Id)
        {
            return _Context.Accounts.Include(x => x.Store).FirstOrDefaultAsync(a => a.Id == Id && a.IsDeleted == false);
        }

        public async Task<IList<Account>> GetAccounts()
        {
            return await _Context.Accounts.Include(x => x.Store).OrderByDescending(a => a.IsDeleted == false).ToListAsync();
        }
    }
    public class EmployeeAccountRepo : GenericRepo<EmployeeAccount>, IEmployeeAccountRepo
    {
        public EmployeeAccountRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<EmployeeAccount> GetAccount(int EmployeeId)
        {
            return await _Context.EmployeeAccounts.Include(x => x.Employee).ThenInclude(c => c.User).FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        }

        public async Task<IList<EmployeeAccount>> GetAccounts()
        {
            return await _Context.EmployeeAccounts.Include(x => x.Employee).ThenInclude(c => c.User).ToListAsync();
        }
    }
}
