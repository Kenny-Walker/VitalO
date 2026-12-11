using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateChatDto
    {
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public CreateMessageDto CreateMessage { get; set; }
    }

    public class GetChatDto
    {
        public int Id { get; set; }
        public int ModelId { get; set; }
        public GetAIModelDto AIModel { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public List<GetMessageDto> Messages { get; set; }

    }
    public class ChatResponse : BaseResponse
    {
        public List<GetChatDto> Data { get; set; } = new List<GetChatDto>();
    }
    public class SingleChatResponse : BaseResponse
    {
        public GetChatDto Data { get; set; } = new GetChatDto();
    }
}
