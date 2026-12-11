using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface ICardRepo : IGenericRepo<Card>
    {
        Task<Card> GetCard(int UserId);
    }
}
