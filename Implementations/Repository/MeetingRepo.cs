using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class MeetingRepo : GenericRepo<Meeting>, IMeetingRepo
    {
        public MeetingRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Meeting> GetMeeting(int Id)
        {
            return await _Context.Meetings.Include(x => x.User).FirstOrDefaultAsync(v => v.Id == Id && v.IsDeleted == false);
        }

        public async Task<IList<Meeting>> GetMeetings(int TeamId)
        {
            return await _Context.Meetings.Include(x => x.User).OrderByDescending(x => x.TeamId == TeamId && x.IsDeleted == false).ToListAsync();
        }
    }
}
