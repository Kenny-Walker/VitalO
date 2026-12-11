using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class AddIncomeDto
    {
        public int? StoreId { get; set; }
        public int? ProductId { get; set; }
        public string Description { get; set; }
        public double IncomeToday { get; set; }
        public DateOnly Date { get; set; }
    }
    public class GetIncomeDto
    {
        public int Id { get; set; }
        public int? StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public int? ProductId { get; set; }
        public GetProductDetailsDto Product { get; set; }
        public string Description { get; set; }
        public double IncomeToday { get; set; }
        public double IncomeMonth { get; set; }
        public DateOnly Date { get; set; }
    }
    
    public class IncomeResponse : BaseResponse
    {
        public List<GetIncomeDto> Data { get; set; } = new List<GetIncomeDto>();
    }

}
