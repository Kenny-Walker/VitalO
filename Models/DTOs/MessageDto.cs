using Microsoft.AspNetCore.Http;

namespace VitalO.Models.DTOs
{
    public class CreateMessageDto
    {
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }

    public class UpdateMessageDto
    {
        public int Id { get; set; }
        public string Info { get; set; } = string.Empty;
        public DateTime Time { get; set; }
    }

    public class GetMessageDto
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public string? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }

    public class MessageResponse : BaseResponse
    {
        public List<GetMessageDto> Data { get; set; } = new List<GetMessageDto>();
    }
}