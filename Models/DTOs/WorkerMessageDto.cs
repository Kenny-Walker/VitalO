using VitalO.Entities;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateWorkerTeamMessageDto
    {
        public int? PreviousMessageId { get; set; }
        public int WorkerChatId { get; set; }
        public int? ModelId { get; set; }
        public int? SenderId { get; set; }
        public List<int> ReceiverId { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class UpdateWorkerTeamMessageDto
    {
        public int? Id { get; set; }
        public int? SenderId { get; set; }
        public int? UserAdminId { get; set; }
        public string? Info { get; set; }
    }
    public class GetWorkerTeamMessageDto
    {
        public int Id { get; set; }
        public int? PreviousMessageId { get; set; }
        public GetWorkerTeamMessageDto? PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public int? ModelId { get; set; }
        public GetAIModelDto? Model { get; set; }
        public int? SenderId { get; set; }
        public GetUserDto Sender { get; set; }
        public List<int?> ReceiverId { get; set; }
        public List<GetUserDto> Receivers { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
    public class CreateWorkerMessageDto
    {
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime ScheduledTime { get; set; }
    }
    public class UpdateWorkerMessageDto
    {
        public int Id { get; set; }
        public string Info { get; set; }
        public DateTime Time { get; set; }
    }
    public class GetWorkerMessageDto
    {
        public int Id { get; set; }
        public int? PreviousMessageId { get; set; }
        public GetWorkerMessageDto PreviousMessage { get; set; }
        public int WorkerChatId { get; set; }
        public int? ModelId { get; set; }
        public GetAIModelDto Model { get; set; }
        public int? SenderId { get; set; }
        public int? ReceiverId { get; set; }
        public string? File { get; set; } = "";
        public string? Info { get; set; }
        public DateTime Time { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
    public class WorkerMessageResponse : BaseResponse
    {
        public List<GetWorkerMessageDto> Data { get; set; } = new List<GetWorkerMessageDto>();
    }
    public class WorkerTeamMessageResponse : BaseResponse
    {
        public List<GetWorkerTeamMessageDto> Data { get; set; } = new List<GetWorkerTeamMessageDto>();
    }
}
