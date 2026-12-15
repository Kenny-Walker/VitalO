using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class WorkerTeamMessage
    {
        public int? PreviousMessageId { get; set; }
        public WorkerTeamMessage? PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public int? ModelId { get; set; }
        public AIModel Model { get; set; }
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public List<int> ReceiverId { get; set; }
        public List<User> Receivers { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class WorkerMessage
    {
        public int? PreviousMessageId { get; set; }
        public WorkerMessage? PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public List<int?> ModelId { get; set; }
        public List<AIModel> Model { get; set; }
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public int? ReceiverId { get; set; }
        public User Receiver { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
}
