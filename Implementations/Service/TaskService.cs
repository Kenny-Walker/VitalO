using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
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

        public async Task<BaseResponse> ChangeTaskStatus(int Id, StatusTask status)
        {
            var task = await _taskRepo.GetAsync(x => x.Id == Id);
            if (task == null)
            {
                return new BaseResponse()
                {
                    Message = "Task Not Found",
                    Success = false
                };
            }
            task.TaskStatus = status;
            if (status == StatusTask.Completed)
            {
                task.IsCompleted = true;
                task.CompletedDate = DateTime.Now;
                var dnotification = new Notification()
                {
                    UserId = task.DesignatorId,
                    EntityId = task.Id,
                    Entity = Entities.Enums.EntityType.Task,
                    Details = $"Task {status}",
                };
                await _notificationRepo.CreateAsync(dnotification);
            }
            if (status == StatusTask.Cancelled)
            {
                task.IsCompleted = false;
                task.CompletedDate = null;
                foreach(var x in task.AsigneeId)
                {
                    var asignee = await _userRepo.GetAsync(s => s.Id == x);
                    var annotification = new Notification()
                    {
                        UserId = x,
                        EntityId = task.Id,
                        Entity = Entities.Enums.EntityType.Task,
                        Details = $"Task {status}",
                    };
                    await _notificationRepo.CreateAsync(annotification);
                };
            }
            await _taskRepo.UpdateAsync(task);
            return new BaseResponse()
            {
                Message = "Task Status Updated Successfully",
                Success = true
            };
        }

        public async Task<BaseResponse> CreateTask(CreateTasksDto createTasks)
        {
            var team = await _teamRepo.GetTeam(createTasks.TeamId);
            var user = await _userRepo.GetAsync(x => x.Id == createTasks.DesignatorId);
            if (team == null || user == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid Team or User",
                    Success = false
                };
            }
            var AssigneeList = new List<int?>();
            foreach (var x in createTasks.AsigneeId)
            {
                var asignee = await _userRepo.GetAsync(s => s.Id == x);
                if (asignee == null)
                {
                    return new BaseResponse()
                    {
                        Message = "Invalid Asignee",
                        Success = false
                    };
                }
                AssigneeList.Add(x);
            }
            var task = new Tasks()
            {
                TaskName = createTasks.TaskName,
                TaskDescription = createTasks.TaskDescription,
                DueDate = createTasks.DueDate,
                DesignatorId = createTasks.DesignatorId,
                TeamId = createTasks.TeamId,
                IsCompleted = false,
                TaskStatus = StatusTask.Pending,
                AsigneeId = AssigneeList
            };
            await _taskRepo.CreateAsync(task);
            foreach(var x in AssigneeList)
            {
                var assignee = await _userRepo.GetAsync(s => s.Id == x);
                
                var AssigneeNotification = new Notification()
                {
                    UserId = x,
                    EntityId = task.Id,
                    Entity = Entities.Enums.EntityType.Task,
                    Details = $"New Task Assigned by {user.FirstName} {user.LastName}",
                };
                await _notificationRepo.CreateAsync(AssigneeNotification);
            }
            return new BaseResponse()
            {
                Message = "Task Created Successfully",
                Success = true
            };
        }

        public async Task<TasksResponse> GetTeamTasks(int TeamId)
        {
            var task = await _taskRepo.GetAllAsync(x => x.TeamId == TeamId);
            if (task == null)
            {
                return new TasksResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Tasks",
                    Success = false
                };
            }
            var taskList = new List<GetTasksDto>();
            foreach (var x in task) taskList.Add(GetTaskDetails(x));
            return new TasksResponse
            {
                Data = taskList,
                Success = true,
                Message = "Tasks Retrieved"
            };
        }

        public async Task<TasksResponse> GetUserTasks(int UserId)
        {
            var task = await _taskRepo.GetAllAsync(x => x.AsigneeId.Contains(UserId) || x.DesignatorId == UserId);
            if (task == null)
            {
                return new TasksResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Tasks",
                    Success = false
                };
            }
            var taskList = new List<GetTasksDto>();
            foreach (var x in task) taskList.Add(GetTaskDetails(x));
            return new TasksResponse
            {
                Data = taskList,
                Success = true,
                Message = "Tasks Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateTask(UpdateTasksDto updateTasks)
        {
            var task = await _taskRepo.GetAsync(x => x.Id == updateTasks.Id);
            if (task == null)
            {
                return new BaseResponse()
                {
                    Message = "Task Not Found",
                    Success = false
                };
            }
            var AssigneeList = new List<int?>();
            foreach (var x in updateTasks.AsigneeId)
            {
                var asignee = await _userRepo.GetAsync(s => s.Id == x);
                if (asignee == null)
                {
                    return new BaseResponse()
                    {
                        Message = "Invalid Asignee",
                        Success = false
                    };
                }
                AssigneeList.Add(x);
            }
            task.TaskName = updateTasks.TaskName;
            task.TaskDescription = updateTasks.TaskDescription;
            task.DueDate = updateTasks.DueDate;
            task.AsigneeId = AssigneeList;
            await _taskRepo.UpdateAsync(task);
            return new BaseResponse()
            {
                Message = "Task Updated Successfully",
                Success = true
            };
        }
        public GetTasksDto GetTaskDetails(Tasks x)
        {
            return new GetTasksDto()
            {
                Id = x.Id,
                TaskName = x.TaskName,
                TaskDescription = x.TaskDescription,
                DueDate = x.DueDate,
                DesignatorId = x.DesignatorId,
                Designator = new GetUserDto()
                {
                    FirstName = x.Designator.FirstName,
                    LastName = x.Designator.LastName,
                    Email = x.Designator.Email,
                    Picture = x.Designator.Picture,
                    UserType = x.Designator.UserType,
                },
                TeamId = x.TeamId,
                IsCompleted = x.IsCompleted,
                TaskStatus = x.TaskStatus,
                CompletedDate = x.CompletedDate,
                AsigneeId = x.AsigneeId,
                Assignee = x.Assignee.Select(s => new GetUserDto()
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email,
                    Picture = s.Picture,
                    UserType = s.UserType,
                }).ToList()
            };
        }
    }
}
