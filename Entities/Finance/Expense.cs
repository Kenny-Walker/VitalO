using Microsoft.EntityFrameworkCore.Storage;
using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Expense : AuditableEntity
    {
        public int? StoreId { get; set; }
        public Store? Store { get; set; }
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        public string Description { get; set; }
        public double ExpenseToday { get; set; }
        public DateOnly Date { get; set; }
        
    }
}
