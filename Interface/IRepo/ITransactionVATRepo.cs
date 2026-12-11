using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface ITransactionVATRepo : IGenericRepo<TransactionVAT>
    {
        Task<IList<TransactionVAT>> GetTransactionVATs();
        Task<TransactionVAT> GetCurrentTransactionVAT(bool Current);
    }
}
