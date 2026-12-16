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
        Task<BaseResponse> CreateMessage(CreateWorkerTeamMessageDto createWorkerTeamMessage);
        Task<BaseResponse> UpdateMessage(UpdateWorkerTeamMessageDto updateWorkerTeamMessage);
        Task<BaseResponse> DeleteMessage(int Id);
    }
}
