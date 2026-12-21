using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateTasksDto
    {
        public int TeamId { get; set; }
        public int DesignatorId { get; set; }
        public List<int?> AsigneeId { get; set; }
        public DateTime DueDate { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }

    }
    public class UpdateTasksDto
    {
        public int Id { get; set; }
        public int DesignatorId { get; set; }
        public List<int?> AsigneeId { get; set; }
        public DateTime DueDate { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }

    }
    public class GetTasksDto
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int DesignatorId { get; set; }
        public GetUserDto Designator { get; set; }
        public List<int?> AsigneeId { get; set; }
        public List<GetUserDto> Assignee { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public bool IsCompleted { get; set; }
        public StatusTask TaskStatus { get; set; }
    }
    public class TasksResponse : BaseResponse
    {
        public List<GetTasksDto> Data { get; set; } = new List<GetTasksDto>();
    }
}
