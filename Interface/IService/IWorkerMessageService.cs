using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IWorkerMessageService
    {
        Task<BaseResponse> CreateMessage(CreateWorkerMessageDto createWorkerMessage);
        Task<BaseResponse> UpdateMessage(UpdateWorkerMessageDto updateWorkerMessage);
        Task<BaseResponse> DeleteMessage(int Id);
    }
    public interface IWorkerTeamMessageService
    {
        Task<BaseResponse> CreateTeamMessage(CreateWorkerTeamMessageDto createWorkerTeamMessage);
        Task<BaseResponse> UpdateTeamMessage(UpdateWorkerTeamMessageDto updateWorkerTeamMessage);
        Task<BaseResponse> DeleteTeamMessage(int Id, int UserId);
    }
}
