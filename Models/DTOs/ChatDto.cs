using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateChatDto
    {
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public CreateMessageDto CreateMessage { get; set; } = new CreateMessageDto();
    }

    public class SendMessagePromptDto
    {
        public int? ChatId { get; set; }
        public int? ModelId { get; set; }
        public int UserId { get; set; }
        public string Info { get; set; } = string.Empty;
        public IFormFile? File { get; set; }
        public bool IsScheduled { get; set; }
        public DateTime? ScheduledTime { get; set; }
        public string EntityTypeHint { get; set; } = "General";
        public decimal? AmountHint { get; set; }
    }

    public class PendingTaskActionDto
    {
        public string ActionKey { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public bool RequiresConfirmation { get; set; } = true;
    }

    public class GetChatDto
    {
        public int Id { get; set; }
        public int ModelId { get; set; }
        public GetAIModelDto AIModel { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public List<GetMessageDto> Messages { get; set; } = new List<GetMessageDto>();
    }

    public class ChatResponse : BaseResponse
    {
        public List<GetChatDto> Data { get; set; } = new List<GetChatDto>();
    }

    public class SingleChatResponse : BaseResponse
    {
        public GetChatDto Data { get; set; } = new GetChatDto();
    }

    public class ChatAiTurnResponse : BaseResponse
    {
        public GetChatDto? Chat { get; set; }
        public int? InteractionLogId { get; set; }
        public bool IsDeferred { get; set; }
        public string? PredictedMlLabel { get; set; }
        public PendingTaskActionDto? ProposedTask { get; set; }
    }
}