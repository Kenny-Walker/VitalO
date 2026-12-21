using VitalO.Entities.Workers;
using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IWorkerChatService
    {
        Task<WorkerChatResponse> GetUserChats(int UserId);
    }
    public interface IWorkerTeamChatService
    {
        Task<BaseResponse> CreateTeamChat(CreateWorkerTeamChatDto createWorkerTeam);
        Task<BaseResponse> UpdateTeamChat(UpdateWorkerTeamChatDto updateWorkerTeam);
        Task<WorkerTeamChatResponse> GetTeamChats(int UserId);
        Task<BaseResponse> DeleteTeamChat(int Id);
        Task<WorkerTeamChatResponse> GetAllTeamChats(int TeamId);
    }
    public interface IWorkerChatMembersService
    {
        Task<BaseResponse> AddChatMember(AddChatMemberDto addChatMember);
        Task<BaseResponse> UpdateChatMemberStatus(UpdateChatMemberStatusDto updateChatMember);
        Task<BaseResponse> RemoveChatMember(int Id);
    }
}
