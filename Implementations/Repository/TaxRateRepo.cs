using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class TaxRateRepo : GenericRepo<TaxRate>, ITaxRateRepo
    {
        public TaxRateRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<TaxRate> CurrentTaxRate(bool Current)
        {
            return await _Context.TaxRates.FirstOrDefaultAsync(x => x.isCurrent == Current);
        }

        public async Task<IList<TaxRate>> GetTaxRates()
        {
            return await _Context.TaxRates.OrderBy(x => x.Date).ToListAsync();
        }
    }
}
