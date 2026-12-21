using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class WorkerChatMembers : AuditableEntity
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public User Member { get; set; }
        public bool IsAdmin { get; set; }
    }
}
