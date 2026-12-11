using VitalO.Entities;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class VATService : IVATService
    {
        IVATRepo _vatRepo;
        INotificationRepo _notificationRepo;
        ITransactionVATRepo _transactionVAtRepo;
        public VATService(IVATRepo vatRepo, INotificationRepo notificationRepo, ITransactionVATRepo transactionVATRepo)
        {
            _vatRepo = vatRepo;
            _notificationRepo = notificationRepo;
            _transactionVAtRepo = transactionVATRepo;
        }

        public async Task<BaseResponse> CreateVAT(CreateVATDto createVAT)
        {
            var vat = new VAT()
            {
                Rate = createVAT.Rate,
            };
            await _vatRepo.CreateAsync(vat);
            var transactionVAT = new TransactionVAT()
            {
                VATId = vat.Id,
                isCurrent = false
            };
            await _transactionVAtRepo.CreateAsync(transactionVAT);
            var notifification = new Notification()
            {
                UserId = null,
                Entity = Entities.Enums.EntityType.VAT,
                EntityId = vat.Id,
                Details = "New VAT Rate Added"
            };
            await _notificationRepo.CreateAsync(notifification);
            return new BaseResponse()
            {
                Message = "VAT Rate Added",
                Success = true
            };

        }

        public async Task<BaseResponse> DeleteVAT(int id)
        {
            var vat = await _vatRepo.GetAsync(x => x.Id == id);
            if(vat == null)
            {
                return new BaseResponse()
                {
                    Message = "Error",
                    Success = false
                };
            }
            vat.IsDeleted = true;
            await _vatRepo.DeleteAsync(vat);
            return new BaseResponse()
            {
                Message = "VAT Rate Deleted",
                Success = true
            };
        }
    }
}
