using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IEmployeeTeamRepo : IGenericRepo<EmployeeTeam>
    {
        Task<EmployeeTeam> GetEmployeeTeam(int UserId);
    }
}
