using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class WorkerTeamChat : AuditableEntity
    {
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public List<WorkerChatAdmin> Admin { get; set; }
        public List<int> ModelIds { get; set; }
        public List<AIModel> AIModel { get; set; }
        public List<WorkerChatMembers> Members { get; set; }
        public List<WorkerMessage> Messages { get; set; }
    }
    public class WorkerChat : AuditableEntity
    {
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public int? ReceiverId { get; set; }
        public User Receiver { get; set; }
        public List<WorkerMessage> Messages { get; set; }
    }
}
