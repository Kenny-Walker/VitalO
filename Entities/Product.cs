using VitalO.Contracts;
using VitalO.Entities.Enums;

namespace VitalO.Entities
{
    public class Product : AuditableEntity
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Description { get; set; }
        public ProductType Type { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string QRCode { get; set; }

    }
}
