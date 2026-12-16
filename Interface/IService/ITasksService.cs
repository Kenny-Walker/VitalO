using VitalO.Entities.Enums;
using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITasksService
    {
        Task<BaseResponse> CreateTask(CreateTasksDto createTasks);
        Task<BaseResponse> UpdateTask(UpdateTasksDto updateTasks);
        Task<TasksResponse> GetUserTasks(int UserId);
        Task<TasksResponse> GetTeamTasks(int TeamId);
        Task<BaseResponse> ChangeTaskStatus(int Id, StatusTask status);
    }
}
