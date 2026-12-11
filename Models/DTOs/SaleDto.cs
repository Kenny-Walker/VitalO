using VitalO.Contracts;
using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class GetSaleDto
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public GetProductDetailsDto Product { get; set; }
        public double RevenueToday { get; set; }
        public double TotalRevenue { get; set; }
        public int SalesToday { get; set; } //Initialize Background Service to check the date of the sale before creating a new sale every day
        public int TotalSales { get; set; }
        public DateOnly Date { get; set; }
    }
    public class SaleResponse : BaseResponse
    {
        public List<GetSaleDto> Data { get; set; } = new List<GetSaleDto>();
    }
}
