using VitalO.Contracts;

namespace VitalO.Entities
{
    public class OrderProduct : AuditableEntity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int ProductQuantity { get; set; }
    }

    public class OrderOTCProduct : AuditableEntity
    {
        public int OrderOTCId { get; set; }
        public OrderOTC Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int ProductQuantity { get; set; }
    }
}
