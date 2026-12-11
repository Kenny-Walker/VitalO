using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class EmailRepo : GenericRepo<Email>, IEmailRepo
    {
        public EmailRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<IList<Email>> GetAllEmails()
        {
            return await _Context.Emails.Include(x => x.Customer).ThenInclude(x => x.User).OrderByDescending(x  => x.IsDeleted == false).ToListAsync();
        }

        public async Task<Email> GetEmail(int Id)
        {
            return await _Context.Emails.Include(x => x.Customer).ThenInclude(x => x.User).FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }
    }
}
