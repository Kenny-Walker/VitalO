using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class WorkerChatService : IWorkerChatService
    {
        IWorkerChatRepo _workerChatRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public WorkerChatService(IWorkerChatRepo workerChatRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _workerChatRepo = workerChatRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public Task<WorkerChatResponse> GetUserChats(int UserId)
        {
            throw new NotImplementedException();
        }
    }
    public class WorkerTeamChatService : IWorkerTeamChatService, IWorkerChatMembersService
    {
        IWorkerTeamChatRepo _workerChatRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public WorkerTeamChatService(IWorkerTeamChatRepo workerChatRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _workerChatRepo = workerChatRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public Task<BaseResponse> AddChatMember(AddChatMemberDto addChatMember)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> CreateTeamChat(CreateWorkerTeamChatDto createWorkerTeam)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> DeleteTeamChat(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<WorkerTeamChatResponse> GetAllTeamChats()
        {
            throw new NotImplementedException();
        }

        public Task<WorkerTeamChatResponse> GetTeamChats(int UserId)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> RemoveChatMember(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> UpdateChatMemberStatus(UpdateChatMemberStatusDto updateChatMember)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> UpdateTeamChat(UpdateWorkerTeamChatDto updateWorkerTeam)
        {
            throw new NotImplementedException();
        }
    }
}
