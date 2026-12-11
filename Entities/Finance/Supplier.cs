using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Supplier : AuditableEntity
    {
        public List<StoreSupplier> StoreSuppliers { get; set; }
        public string SupplierName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        
    }
}
