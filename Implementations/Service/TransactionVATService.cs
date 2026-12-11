using VitalO.Entities;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class TransactionVATService : ITransactionVATService
    {
        ITransactionVATRepo _transactionVATRepo;
        IVATRepo _vatRepo;
        public TransactionVATService(ITransactionVATRepo transactionVATRepo, IVATRepo vatRepo)
        {
            _transactionVATRepo = transactionVATRepo;
            _vatRepo = vatRepo;
        }

        public async Task<TransactionVATResponse> GetTransactionVATs()
        {
            var vat = await _transactionVATRepo.GetTransactionVATs();
            if (vat == null)
            {
                return new TransactionVATResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Transaction VATs",
                    Success = false
                };
            }
            var vatList = new List<GetTransactionVATDto>();
            foreach (var x in vat) vatList.Add(GetTransactionVATDetails(x));
            return new TransactionVATResponse
            {
                Data = vatList,
                Success = true,
                Message = "Transaction VATs Retrieved"
            };
        }

        public async Task<BaseResponse> SetTransactionVAT(SetTransactionVATDto setTransactionVAT)
        {
            var vat = await _vatRepo.GetAsync(x => x.Id == setTransactionVAT.VATId);
            var transactionVAT = await _transactionVATRepo.GetTransactionVATs();
            var setVAT = await _transactionVATRepo.GetAsync(x => x.VATId == setTransactionVAT.VATId);
            if (transactionVAT == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve VAT",
                    Success = false,
                };
            }
            foreach(var x in transactionVAT)
            {
                x.isCurrent = false;
                await _transactionVATRepo.UpdateAsync(x);
            }
            setVAT.isCurrent = true;
            await _transactionVATRepo.UpdateAsync(setVAT);
            return new BaseResponse()
            {
                Message = "VAT updated successfully",
                Success = true,
            };
        }
        public GetTransactionVATDto GetTransactionVATDetails(TransactionVAT x)
        {
            return new GetTransactionVATDto()
            {
                Id = x.Id,
                VATId = x.VATId,
                VAT = new GetVATDto()
                {
                    Id = x.VAT.Id,
                    Rate = x.VAT.Rate
                },
                isCurrent = x.isCurrent,
                Date = x.Date
            };
        }
    }
}
