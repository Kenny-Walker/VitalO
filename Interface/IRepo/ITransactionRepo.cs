using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface ITransactionRepo : IGenericRepo<Transaction>
    {
        Task<Transaction> GetTransactionById(int id);
        Task<IList<Transaction>> GetTransactionsByUserId(int UserId);
        Task<IList<Transaction>> GetAllTransactions();
    }
}
