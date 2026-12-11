using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class TransactionVATRepo : GenericRepo<TransactionVAT>, ITransactionVATRepo
    {
        public TransactionVATRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<TransactionVAT> GetCurrentTransactionVAT(bool Current)
        {
            return await _Context.TransactionVATs.Include(x => x.VAT).FirstOrDefaultAsync(x => x.isCurrent == Current);
        }

        public async Task<IList<TransactionVAT>> GetTransactionVATs()
        {
            return await _Context.TransactionVATs.Include(x => x.VAT).OrderBy(x => x.Date).ToListAsync();
        }
    }
}
