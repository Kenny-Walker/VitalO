using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;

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
            return await _Context.Chats
                .Include(e => e.AIModel)
                .Include(x => x.User)
                .Include(c => c.Messages.Where(m => m.IsDeleted == false))
                .Where(x => x.IsDeleted == false)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<Chat?> GetChatById(int Id)
        {
            return await _Context.Chats
                .Include(e => e.AIModel)
                .Include(x => x.User)
                .Include(c => c.Messages.Where(m => m.IsDeleted == false))
                .FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<Chat>> GetChatsByUserId(int UserId)
        {
            return await _Context.Chats
                .Include(e => e.AIModel)
                .Include(x => x.User)
                .Include(c => c.Messages.Where(m => m.IsDeleted == false))
                .Where(x => x.UserId == UserId && x.IsDeleted == false)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<Chat?> GetLatestChatByUserAndModelAsync(int userId, int modelId)
        {
            return await _Context.Chats
                .Include(e => e.AIModel)
                .Include(x => x.User)
                .Include(c => c.Messages.Where(m => m.IsDeleted == false))
                .Where(x => x.UserId == userId && x.ModelId == modelId && x.IsDeleted == false)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }
    }
}