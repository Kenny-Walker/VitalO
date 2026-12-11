using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITransactionService
    {
        Task<BaseResponse> CreateTransaction(CreateTransactionDto createTransaction);
        Task<TransactionResponse> GetTransactionByUserId(int UserId);
        Task<TransactionResponse> GetAllTransactions();
    }
}
