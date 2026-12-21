using VitalO.Contracts;
using VitalO.Entities.Finance;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;

namespace VitalO.Entities
{
    public class Store : AuditableEntity
    {
        public int? EmployeeId { get; set; }
        public Employee Manager { get; set; } 
        public List<StoreEmployee> StoreEmployees { get; set; }
        public List<StoreSupplier> StoreSuppliers { get; set; }
        public int? RegionId { get; set; }
        public string StoreName { get; set; }
        public List<Product> Product { get; set; }
        public string? Address { get; set; }
        public string? QRCode { get; set; }
        public string? State { get; set; }
        public string? City {  get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public Account Account { get; set; }
    }
}
