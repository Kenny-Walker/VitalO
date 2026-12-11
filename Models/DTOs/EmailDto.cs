using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateEmailDto
    {
        public string? Title { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class SendEmailDto
    {
        public List<int?> ReceiverId { get; set; }
        public int EmailId { get; set; } 
    }
    public class GetEmailDto
    {
        public int Id { get; set; }
        public List<int> ReceiverId { get; set; }
        public List<GetCustomerDto> Customer { get; set; }
        public string? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class EmailResponse : BaseResponse
    {
        public List<GetEmailDto> Data { get; set; } = new List<GetEmailDto>();
    }
}
