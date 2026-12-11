using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class MessageRepo : GenericRepo<Message>, IMessageRepo
    {
        public MessageRepo(VitalOContext Context) 
        {
            _Context = Context;
        }
        public async Task<Message> GetMessageById(int id)
        {
            return await _Context.Messages.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);
        }
        public async Task<IList<Message>> GetMessagesByChatId(int chatId)
        {
            return await _Context.Messages.OrderByDescending(x => x.ChatId == chatId && x.IsDeleted == false).ToListAsync();
        }
    }
}
