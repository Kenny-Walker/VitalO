using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class NotificationRepo : GenericRepo<Notification>, INotificationRepo
    {
        public NotificationRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<IList<Notification>> GetAllNotifications()
        {
            return await _Context.Notifications.Include(x => x.User).OrderByDescending(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<Notification> GetNotification(int Id)
        {
            return await _Context.Notifications.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IList<Notification>> GetNotificationsByUserId(int UserId)
        {
            return await _Context.Notifications.Include(x => x.User).OrderByDescending(x => x.UserId == UserId).ToListAsync();
        }

    }
}
