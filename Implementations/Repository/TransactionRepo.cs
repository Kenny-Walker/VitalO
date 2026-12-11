using VitalO.Context;

using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace VitalO.Implementations.Repo
{
    public class TransactionRepo : GenericRepo<Transaction>, ITransactionRepo
    {
        public TransactionRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Transaction>> GetAllTransactions()
        {
            return await _Context.Transactions.Include(x => x.Order).Include(x => x.User).OrderByDescending(x => x.CreatedOn).ToListAsync();
        }

        public async Task<Transaction> GetTransactionById(int id)
        {
            return await _Context.Transactions.Include(x => x.Order).Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IList<Transaction>> GetTransactionsByUserId(int UserId)
        {
            return await _Context.Transactions.Include(x => x.Order).Include(x => x.User).OrderByDescending(x => x.UserId == UserId).ToListAsync();
        }
    }
}
