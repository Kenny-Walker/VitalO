using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITransactionVATService
    {
        Task<BaseResponse> SetTransactionVAT(SetTransactionVATDto setTransactionVAT);
        Task<TransactionVATResponse> GetTransactionVATs();
    }
}
