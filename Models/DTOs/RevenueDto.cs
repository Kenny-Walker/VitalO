namespace VitalO.Models.DTOs
{
    public class GetRevenueDto
    {
        public double MonthlyRevenue { get; set; }
        public double YearlyRevenue { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Quarter { get; set; }
    }
    public class RevenueResponse : BaseResponse
    {
        public List<GetRevenueDto> Data { get; set; } = new List<GetRevenueDto>();
    }
}
