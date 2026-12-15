using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class WorkerChat : AuditableEntity
    {
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public List<int> ModelIds { get; set; }
        public List<AIModel> AIModel { get; set; }
        public List<int> UserIds { get; set; }
        public List<User> User { get; set; }
        public List<WorkerMessage> Messages { get; set; }
    }
}
