using VitalO.Entities;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateWorkerMessageDto
    {
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
    }
    public class UpdateWorkerMessageDto
    {
        public int Id { get; set; }
        public string Info { get; set; }
        public DateTime Time { get; set; }
    }
    public class WorkerTeamMessage
    {
        public int? PreviousMessageId { get; set; }
        public WorkerTeamMessage? PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public int? ModelId { get; set; }
        public AIModel Model { get; set; }
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public List<int> ReceiverId { get; set; }
        public List<User> Receivers { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class GetWorkerMessageDto
    {
        public int? PreviousMessageId { get; set; }
        public GetWorkerMessageDto? PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public List<int?> ModelId { get; set; }
        public List<AIModel> Model { get; set; }
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public int? ReceiverId { get; set; }
        public User Receiver { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
    public class WorkerMessageResponse : BaseResponse
    {
        public List<GetWorkerMessageDto> Data { get; set; } = new List<GetWorkerMessageDto>();
    }
}
