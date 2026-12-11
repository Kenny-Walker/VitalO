using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class OrderRepo : GenericRepo<Order>, IOrderRepo
    {
        public OrderRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Order> GetOrder(int Id)
        {
            return await _Context.Orders.Include(x => x.Store).Include(t => t.OrderProduct).ThenInclude(i=> i.Product).Include(c => c.User).Include(r => r.Transcation).FirstOrDefaultAsync(d => d.Id == Id);
        }

        public async Task<IList<Order>> GetOrders()
        {
            return await _Context.Orders.Include(x => x.Store).Include(t => t.OrderProduct).ThenInclude(i => i.Product).Include(c => c.User).Include(r => r.Transcation).OrderByDescending(y => y.LastModifiedOn <= DateTime.UtcNow).ToListAsync();
        }

        public async Task<Order> GetQROrder(string QRCode)
        {
            return await _Context.Orders.Include(x => x.Store).Include(t => t.OrderProduct).ThenInclude(i => i.Product).Include(c => c.User).Include(r => r.Transcation).FirstOrDefaultAsync(d => d.QRCode == QRCode && d.IsDeleted == false);
        }

        public async Task<IList<Order>> GetStoreOrders(int StoreId)
        {
            return await _Context.Orders.Include(x => x.Store).Include(t => t.OrderProduct).ThenInclude(i => i.Product).Include(c => c.User).Include(r => r.Transcation).OrderByDescending(y => y.LastModifiedOn <= DateTime.UtcNow && y.StoreId == StoreId && y.IsDeleted == false).ToListAsync();
        }

        public async Task<IList<Order>> GetUserOrders(int UserId)
        {
            return await _Context.Orders.Include(x => x.Store).Include(t => t.OrderProduct).ThenInclude(i => i.Product).Include(c => c.User).Include(r => r.Transcation).OrderByDescending(y => y.LastModifiedOn <= DateTime.UtcNow && y.UserId == UserId && y.IsDeleted == false).ToListAsync();
        }
    }

    public class OrderOTCRepo : GenericRepo<OrderOTC>, IOrderOTCRepo
    {
        public OrderOTCRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<OrderOTC> GetOrderOTC(int Id)
        {
            return await _Context.OrderOTCs.Include(x => x.Store).Include(t => t.OrderOTCProduct).ThenInclude(i => i.Product).FirstOrDefaultAsync(y => y.Id == Id);

        }

        public async Task<IList<OrderOTC>> GetOrders()
        {
            return await _Context.OrderOTCs.Include(x => x.Store).Include(t => t.OrderOTCProduct).ThenInclude(i => i.Product).OrderByDescending(y => y.LastModifiedOn <= DateTime.UtcNow || y.CreatedOn <= DateTime.UtcNow).ToListAsync();
        }

        public async Task<IList<OrderOTC>> GetStoreOrders(int StoreId)
        {
            return await _Context.OrderOTCs.Include(x => x.Store).Include(t => t.OrderOTCProduct).ThenInclude(i => i.Product).OrderByDescending(y => y.LastModifiedOn <= DateTime.UtcNow || y.CreatedOn <= DateTime.UtcNow && y.StoreId == StoreId).ToListAsync();
        }
    }
}