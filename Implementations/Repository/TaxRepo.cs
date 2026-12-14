using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class TaxRepo : GenericRepo<Tax>, ITaxRepo
    {
        public TaxRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Tax>> GetTaxes()
        {
            return await _Context.Taxes.Include(x => x.Income).Include(x => x.Expenses).OrderByDescending(x => x.EndDate).ToListAsync();
        }
    }
}
