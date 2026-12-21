using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IChatRepo : IGenericRepo<Chat>
    {
        Task<IList<Chat>> GetChatsByUserId(int UserId);
        Task<IList<Chat>> GetAllChats();
        Task<Chat?> GetChatById(int Id);
        Task<Chat?> GetLatestChatByUserAndModelAsync(int userId, int modelId);
    }
}