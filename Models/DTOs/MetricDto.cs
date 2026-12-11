using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class AddMetricDto
    {
        public int UserId { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
    }
    public class GetMetricDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public double BMI { get; set; }
        public DateTime Date { get; set; }
    }
    public class MetricResponse : BaseResponse
    {
        public List<GetMetricDto> Data { get; set; } = new List<GetMetricDto>();
    }
}
