using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class WorkerMessageService : IWorkerMessageService, IWorkerTeamMessageService
    {
        IWorkerTeamMessageRepo _teamMessageRepo;
        IWorkerMessageRepo _messageRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public WorkerMessageService(IWorkerTeamMessageRepo teamMessageRepo, IWorkerMessageRepo messageRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _teamMessageRepo = teamMessageRepo;
            _messageRepo = messageRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public Task<BaseResponse> CreateMessage(CreateWorkerMessageDto createWorkerMessage)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> CreateMessage(CreateWorkerTeamMessageDto createWorkerTeamMessage)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> DeleteMessage(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> UpdateMessage(UpdateWorkerMessageDto updateWorkerMessage)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> UpdateMessage(UpdateWorkerTeamMessageDto updateWorkerTeamMessage)
        {
            throw new NotImplementedException();
        }
    }
}
