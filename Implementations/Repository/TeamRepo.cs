using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class TeamRepo : GenericRepo<Team>, ITeamRepo
    {
        public TeamRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Team> GetTeam(int Id)
        {
            return await _Context.Teams.Include(a => a.Announcement).ThenInclude(s => s.User).Include(d => d.Meeting).ThenInclude(f => f.User).Include(x => x.Employees).ThenInclude(u => u.Employee).ThenInclude(o => o.User).Include(k => k.Employees).ThenInclude(g => g.Owner).ThenInclude(z => z.User).Include(p => p.Chats).ThenInclude(z => z.Members).ThenInclude(q => q.Member).Include(n => n.Chats).ThenInclude(l => l.AIModels).Include(h => h.Chats).ThenInclude(w => w.Messages).FirstOrDefaultAsync(v => v.Id == Id);
        }
        public async Task<IList<Team>> GetTeams()
        {
            return await _Context.Teams.Include(a => a.Announcement).ThenInclude(s => s.User).Include(d => d.Meeting).ThenInclude(f => f.User).Include(x => x.Employees).ThenInclude(u => u.Employee).ThenInclude(o => o.User).Include(k => k.Employees).ThenInclude(g => g.Owner).ThenInclude(z => z.User).Include(p => p.Chats).ThenInclude(z => z.Members).ThenInclude(q => q.Member).Include(n => n.Chats).ThenInclude(l => l.AIModels).Include(h => h.Chats).ThenInclude(w => w.Messages).OrderByDescending(v => v.LastModifiedOn <= DateTime.UtcNow).ToListAsync();
        }
        public async Task<IList<Team>> GetEmployeeTeams(int UserId)
        {
            return await _Context.Teams.Include(a => a.Announcement).ThenInclude(s => s.User).Include(d => d.Meeting).ThenInclude(f => f.User).Include(x => x.Employees).ThenInclude(u => u.Employee).ThenInclude(o => o.User).Include(k => k.Employees).ThenInclude(g => g.Owner).ThenInclude(z => z.User).Include(p => p.Chats).ThenInclude(z => z.Members).ThenInclude(q => q.Member).Include(n => n.Chats).ThenInclude(l => l.AIModels).Include(h => h.Chats).ThenInclude(w => w.Messages).OrderByDescending(v => v.Employees.Where(t => (t.UserId == UserId || t.UserOwnerId == UserId) && t.LastModifiedOn <= DateTime.UtcNow)).ToListAsync();
        }
    }
}
