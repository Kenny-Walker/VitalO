using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Tasks : AuditableEntity
    {
        public int TeamId { get; set; }
        public int DesignatorId { get; set; }
        public User Designator { get; set; }
        public List<int?> AsigneeId { get; set; }
        public List<User> Assignee { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public StatusTask TaskStatus { get; set; } = StatusTask.Pending;
    }
}
