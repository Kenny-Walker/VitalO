using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class WorkerChatAdmin
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public User Admin { get; set; }
    }
    public class WorkerChatMembers
    {
        public int WorkerChatId { get; set; }
        public int UserId { get; set; }
        public User Member { get; set; }
    }
}
