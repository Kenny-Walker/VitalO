using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITeamService
    {
        Task<BaseResponse> CreateTeam(CreateTeamDto createTeam);
        Task<BaseResponse> AddEmployeeTeam(AddEmployeeTeamDto addEmployee);
        Task<BaseResponse> UpdateTeam(UpdateTeamDto updateTeam);
        Task<TeamResponse> GetTeams();
        Task<BaseResponse> DeleteTeam(int Id);
    }
}
