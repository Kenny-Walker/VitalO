using VitalO.Contracts;
using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class CreateWorkerChatDto
    {
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public int UserId { get; set; }
        public CreateWorkerMessageDto CreateMessage { get; set; }
    }

    public class GetWorkerChatDto
    {
        public int Id { get; set; }
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public List<GetAIModelDto> AIModel { get; set; }
        public List<GetUserDto> User { get; set; }
        public List<GetWorkerMessageDto> Messages { get; set; }
    }
    public class GetWorkerTeamChatDto : AuditableEntity
    {
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public List<GetWorkerChatAdminDto> Admin { get; set; }
        public List<int> ModelIds { get; set; }
        public List<AIModel> AIModel { get; set; }
        public List<GetWorkerChatMembersDto> Members { get; set; }
        public List<GetWorkerTeamMessageDto> Messages { get; set; }
    }
    public class WorkerChat : AuditableEntity
    {
        public int? SenderId { get; set; }
        public User Sender { get; set; }
        public int? ReceiverId { get; set; }
        public User Receiver { get; set; }
        public List<WorkerMessage> Messages { get; set; }
    }
    public class ChatWorkerResponse : BaseResponse
    {
        public List<GetWorkerChatDto> Data { get; set; } = new List<GetWorkerChatDto>();
    }
}
