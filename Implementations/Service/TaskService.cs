using VitalO.Entities.Enums;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TaskService : ITasksService
    {
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        ITaskRepo _taskRepo;
        ITeamRepo _teamRepo;
        public TaskService(IUserRepo userRepo, INotificationRepo notificationRepo, ITaskRepo taskRepo, ITeamRepo teamRepo)
        {
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
            _taskRepo = taskRepo;
            _teamRepo = teamRepo;
        }

        public Task<BaseResponse> ChangeTaskStatus(int Id, StatusTask status)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> CreateTask(CreateTasksDto createTasks)
        {
            throw new NotImplementedException();
        }

        public Task<TasksResponse> GetTeamTasks(int TeamId)
        {
            throw new NotImplementedException();
        }

        public Task<TasksResponse> GetUserTasks(int UserId)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse> UpdateTask(UpdateTasksDto updateTasks)
        {
            throw new NotImplementedException();
        }
    }
}
