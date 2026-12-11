using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class EmployeeTeamRepo : GenericRepo<EmployeeTeam>, IEmployeeTeamRepo
    {
        public EmployeeTeamRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<EmployeeTeam> GetEmployeeTeam(int UserId)
        {
            return await _Context.EmployeeTeams.Include(x => x.Team).Include(x => x.Employee).Include(x => x.Owner).FirstOrDefaultAsync(x => x.UserId == UserId || x.UserOwnerId == UserId);
        }
    }
}
