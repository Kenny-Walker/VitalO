using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Transaction : AuditableEntity
    {
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public double VATRate { get; set; }
        public double Price { get; set; }
        public double TransactionFee { get; set; }
        public DateTime PurchaseDate { get; set; }
        public bool PaymentStatus { get; set; }
        public string ReferenceNo { get; set; }
    }
}
