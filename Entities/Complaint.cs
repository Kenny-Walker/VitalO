using VitalO.Contracts;

namespace VitalO.Entities
{
    public class Complaint : AuditableEntity
    {
        public int UserId { get; set; }
        public Customer Customer { get; set; }
        public string Details { get; set; }
        public string? File {  get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool isResolved { get; set; } = false;
    }
}
