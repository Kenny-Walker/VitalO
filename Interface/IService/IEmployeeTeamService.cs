using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IEmployeeTeamService
    {
        Task<EmployeeTeamResponse> GetEmployeeTeams(int UserId);
    }
}
