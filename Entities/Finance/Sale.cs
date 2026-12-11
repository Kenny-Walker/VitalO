using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Sale : AuditableEntity
    {
        public int? StoreId { get; set; }
        public int? ProductId { get; set; }
        public Product Product { get; set; }
        public double RevenueToday { get; set; }
        public double TotalRevenue { get; set; }
        public int SalesToday { get; set; }
        public int TotalSales { get; set; }
        public DateOnly Date { get; set; } = new DateOnly();
    }
}
