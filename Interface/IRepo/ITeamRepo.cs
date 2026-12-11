using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface ITeamRepo : IGenericRepo<Team>
    {
        Task<IList<Team>> GetTeams();
        Task<Team> GetTeam(int Id);
    }
}
