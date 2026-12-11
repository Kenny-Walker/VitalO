using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IChatService
    {
        Task<ChatResponse> GetChatsByUserId(int UserId);
    }
}
