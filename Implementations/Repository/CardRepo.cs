using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class CardRepo : GenericRepo<Card>, ICardRepo
    {
        public CardRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Card> GetCard(int UserId)
        {
            return await _Context.Cards.Include(r => r.User).FirstOrDefaultAsync(i => i.UserId == UserId);
        }
    }
}
