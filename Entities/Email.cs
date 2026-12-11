using VitalO.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VitalO.Entities
{
    public class Email : AuditableEntity
    {
        public List<int?> ReceiverId { get; set; }
        public List<Customer> Customer { get; set; }
        public string? Title { get; set; }
        public string? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }

}
