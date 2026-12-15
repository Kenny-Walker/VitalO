using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class CreateWorkerChatDto
    {
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public CreateMessageDto CreateMessage { get; set; }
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
    public class ChatWorkerResponse : BaseResponse
    {
        public List<GetWorkerChatDto> Data { get; set; } = new List<GetWorkerChatDto>();
    }
}
