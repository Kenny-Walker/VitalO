using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Order : AuditableEntity
    {
        public int? TransactionId { get; set; }
        public Transaction Transcation { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int? StoreId { get; set; }
        public Store Store { get; set; }
        public List<OrderProduct> OrderProduct { get; set; }
        public bool isPaid { get; set; }
        public string OrderNo { get; set; }
        public bool? isDelivered { get; set; }
        public bool? isCleared { get; set; }
        public string QRCode { get; set; }
    }
    public class OrderOTC : AuditableEntity
    {
        public int? StoreId { get; set; }
        public Store Store { get; set; }
        public string StoreAddress { get; set; }
        public int? AttendedBy { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<OrderOTCProduct> OrderOTCProduct { get; set; }
        public double VATRate { get; set; }
        public double? Price { get; set; }
        public double? TransactionFee { get; set; }
        public bool? isCleared { get; set; } = false;
        public string OrderNo { get; set; }
    }
}
