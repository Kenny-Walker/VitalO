using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class PAYERepo : GenericRepo<PAYE>, IPAYERepo
    {
        public PAYERepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<PAYE> GetPAYE(int Id)
        {
            return await _Context.PAYEs.FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<PAYE>> GetPAYEs()
        {
            return await _Context.PAYEs.OrderBy(y => y.EmployeeType).ToListAsync();
        }
    }
}
