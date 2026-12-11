using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Income : AuditableEntity
    {
        public int? StoreId { get; set; }
        public Store? Store { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public string Description { get; set; }
        public double IncomeToday { get; set; }
        public double IncomeMonth { get; set; }
        public DateOnly Date { get; set; }
    }
}
