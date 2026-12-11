using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class OwnerRepo : GenericRepo<Owner>, IOwnerRepo
    {
        public OwnerRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Owner>> GetAllOwners()
        {
            return await _Context.Owners.Include(x => x.User).ToListAsync();
        }

        public async Task<Owner> GetOwner(int id)
        {
            return await _Context.Owners.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Owner> GetOwnerByUserId(int UserId)
        {
            return await _Context.Owners.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == UserId);
        }
    }
}
