using VitalO.Contracts;
using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class CreateWorkerTeamChatDto
    {
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public IFormFile? ChatImage { get; set; }
        public int UserId { get; set; }

    }
    public class UpdateWorkerTeamChatDto
    {
        public int Id { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public IFormFile? ChatImage { get; set; }
    }

    public class GetWorkerChatDto
    {
        public int Id { get; set; }
        public int? SenderId { get; set; }
        public GetUserDto Sender { get; set; }
        public int? ReceiverId { get; set; }
        public GetUserDto Receiver { get; set; }
        public List<GetWorkerMessageDto> Messages { get; set; }
    }
    public class GetWorkerTeamChatDto : AuditableEntity
    {
        public int Id { get; set; }
        public int? TeamId { get; set; }
        public string? ChatName { get; set; }
        public string? ChatDescription { get; set; }
        public string? ChatImage { get; set; }
        public List<GetAIModelDto> AIModels { get; set; }
        public List<GetWorkerChatMembersDto> Members { get; set; }
        public List<GetWorkerTeamMessageDto> Messages { get; set; }
    }
    public class WorkerTeamChatResponse : BaseResponse
    {
        public List<GetWorkerTeamChatDto> Data { get; set; } = new List<GetWorkerTeamChatDto>();
    }
    public class WorkerChatResponse : BaseResponse
    {
        public List<GetWorkerChatDto> Data { get; set; } = new List<GetWorkerChatDto>();
    }
}
