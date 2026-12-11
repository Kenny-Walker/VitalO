using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Chat : AuditableEntity
    {
        public int ModelId { get; set; }
        public AIModel AIModel { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public List<Message> Messages { get; set; }
    }
}
