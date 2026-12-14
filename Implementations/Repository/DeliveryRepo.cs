using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class DeliveryRepo : GenericRepo<Delivery>, IDeliveryRepo
    {
        public DeliveryRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Delivery>> GetDeliveries()
        {
            return await _Context.Deliveries.Include(x => x.User).Include(x => x.Store).Include(c => c.Order).ThenInclude(d => d.OrderProduct).ThenInclude(f => f.Product).Include(r => r.Store).ToListAsync();
        }

        public async Task<Delivery> GetDelivery(int Id)
        {
            return await _Context.Deliveries.Include(x => x.User).Include(x => x.Store).Include(c => c.Order).ThenInclude(d => d.OrderProduct).ThenInclude(f => f.Product).Include(r => r.Store).FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IList<Delivery>> GetStoreDeliveries(int StoreId)
        {
            return await _Context.Deliveries.Include(x => x.User).Include(x => x.Store).Include(c => c.Order).ThenInclude(d => d.OrderProduct).ThenInclude(f => f.Product).Include(r => r.Store).OrderByDescending(x => x.CreatedOn <= DateTime.Now && x.StoreId == StoreId).ToListAsync();
        }
    }
}
