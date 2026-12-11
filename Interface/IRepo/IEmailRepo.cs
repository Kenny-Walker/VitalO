using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IEmailRepo : IGenericRepo<Email>
    {
        Task<IList<Email>> GetAllEmails();
        Task<Email> GetEmail(int Id);
    }
}
