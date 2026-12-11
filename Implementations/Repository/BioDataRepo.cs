using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class BioDataRepo : GenericRepo<BioData>, IBioDataRepo
    {
        public BioDataRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<IList<BioData>> GetBioData()
        {
            return await _Context.BioDatas.Include(c => c.User).ToListAsync();
        }

        public async Task<IList<BioData>> GetUserBioData(int UserId)
        {
            return await _Context.BioDatas.Include(c => c.User).Where(y => y.UserId == UserId).ToListAsync();
        }
    }
}
