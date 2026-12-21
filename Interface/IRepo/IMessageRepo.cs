using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IMessageRepo : IGenericRepo<Message>
    {
        Task<Message?> GetMessageById(int id);
        Task<IList<Message>> GetMessagesByChatId(int chatId);
    }
}
