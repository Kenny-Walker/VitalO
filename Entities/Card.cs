using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Card : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public string? CardNumber { get; set; }
        public string? CVV { get; set; }
        public string? MY { get; set; }
    }
}
