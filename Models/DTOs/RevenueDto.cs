namespace VitalO.Models.DTOs
{
    public class GetRevenueDto
    {
        public DateOnly Date { get; set; }
        public double MonthlyRevenue { get; set; }
        public double YearlyRevenue { get; set; }
    }
    public class RevenueResponse : BaseResponse
    {
        public List<GetRevenueDto> Data { get; set; } = new List<GetRevenueDto>();
    }
}
