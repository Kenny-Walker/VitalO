using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class StoreSupplier : AuditableEntity
    {
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }
        public int StoreId { get; set; }
        public Store Store { get; set; }
    }
}
