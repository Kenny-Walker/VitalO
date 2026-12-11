using VitalO.Entities;
using VitalO.Entities.Finance;

namespace VitalO.Models.DTOs
{
    public class AddExpenseDto
    {
        public int? StoreId { get; set; }
        public int? SupplierId { get; set; }
        public string Description { get; set; }
        public double ExpenseToday { get; set; }
        public DateOnly Date { get; set; }
    }
    public class GetExpenseDto
    {
        public int Id { get; set; }
        public int? StoreId { get; set; }
        public int? SupplierId { get; set; }
        public GetSupplierDto? Supplier { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public string Description { get; set; }
        public double ExpenseToday { get; set; }
        public DateOnly Date { get; set; }
    }
    public class ExpenseResponse : BaseResponse
    {
        public List<GetExpenseDto> Data { get; set; } = new List<GetExpenseDto>();
    }
}
