using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using System.Text.Json.Serialization;

namespace VitalO.Entities
{
    public class Customer : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public CustomerStatus Status { get; set; }
        public string? NIN { get; set; }
    }
}
