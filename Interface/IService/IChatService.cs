using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IChatService
    {
        Task<ChatResponse> GetChatsByUserId(int UserId);
        Task<ChatAiTurnResponse> StartChatWithMessageAsync(CreateChatDto request);
        Task<ChatAiTurnResponse> SendMessageAsync(SendMessagePromptDto request);
        Task<ChatAiTurnResponse> ProcessScheduledMessageAsync(int messageId);
        Task<BaseResponse> ConfirmTaskAsync(int interactionLogId, int userId, string actionKey);
    }
}