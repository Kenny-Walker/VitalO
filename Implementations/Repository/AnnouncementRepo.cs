using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class AnnouncementRepo : GenericRepo<Announcement>, IAnnouncementRepo
    {
        public AnnouncementRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Announcement> GetAnnouncement(int Id)
        {
            return await _Context.Announcements.Include(x => x.User).Include(t => t.Team).ThenInclude(c => c.EmployeeTeam).ThenInclude(d => d.Employee).FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<Announcement>> GetTeamAnnouncements(int TeamId)
        {
            return await _Context.Announcements.Include(x => x.User).Include(t => t.Team).ThenInclude(c => c.EmployeeTeam).ThenInclude(d => d.Employee).OrderByDescending(x => x.TeamId == TeamId && x.IsDeleted == false).ToListAsync();
        }
    }
}
