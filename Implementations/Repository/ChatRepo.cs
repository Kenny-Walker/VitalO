using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class ChatRepo : GenericRepo<Chat>, IChatRepo
    {
        public ChatRepo(VitalOContext Context) 
        {
            _Context = Context;
        }
        public async Task<IList<Chat>> GetAllChats()
        {
            return await _Context.Chats.Include(e => e.AIModel).Include(x => x.User).Include(c => c.Messages).OrderByDescending(x => x.IsDeleted == false).ToListAsync();
        }
        public async Task<Chat> GetChatById(int Id)
        {
            return await _Context.Chats.Include(e => e.AIModel).Include(x => x.User).Include(c => c.Messages).FirstOrDefaultAsync(x => x.Id == Id);
        }
        public async Task<IList<Chat>> GetChatsByUserId(int UserId)
        {
            return await _Context.Chats.Include(e => e.AIModel).Include(x => x.User).Include(c => c.Messages).OrderByDescending(x => x.UserId == UserId).ToListAsync();
        }
    }
}
