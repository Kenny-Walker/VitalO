using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Delivery : AuditableEntity
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public bool DeliveryStatus { get; set; } = false;
        public DateTime DeliveryDate { get; set; } = DateTime.Now;
    }
}
