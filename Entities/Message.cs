using VitalO.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VitalO.Entities
{
    public class Message : AuditableEntity
    {
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }

}
