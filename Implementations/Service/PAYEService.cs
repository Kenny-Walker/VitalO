using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class PAYEService : IPAYEService
    {
        IPAYERepo _payeRepo;
        INotificationRepo _notificationRepo;
        public PAYEService(IPAYERepo payeRepo, INotificationRepo notificationRepo)
        {
            _payeRepo = payeRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddPAYE(CreatePAYEDto createPAYE)
        {
            var paye = new PAYE()
            {
                EmployeeType = createPAYE.EmployeeType,
                PAYERate = createPAYE.PAYERate,
            };
            await _payeRepo.CreateAsync(paye);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = paye.Id,
                Entity = Entities.Enums.EntityType.PAYE,
                Details = $"New Paye Rate for {paye.EmployeeType} added",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "New Paye Rate Added",
                Success = true
            };
        }

        public async Task<BaseResponse> DeletePAYE(int Id)
        {
            var paye = await _payeRepo.GetPAYE(Id);
            if(paye == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve PAYE Rate",
                    Success = false
                };
            }
            paye.IsDeleted = true;
            await _payeRepo.DeleteAsync(paye);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = paye.Id,
                Entity = Entities.Enums.EntityType.PAYE,
                Details = $"Paye Rate of {paye.PAYERate} for {paye.EmployeeType} deleted",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "PAYE Rate Deleted",
                Success = true
            };
        }

        public async Task<PAYEResponse> GetPAYE()
        {
            var paye = await _payeRepo.GetPAYEs();
            if (paye == null)
            {
                return new PAYEResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve PAYE Rates",
                    Success = false
                };
            }
            var payeList = new List<GetPAYEDto>();
            foreach (var x in paye) payeList.Add(GetPAYEDetails(x));
            return new PAYEResponse
            {
                Data = payeList,
                Success = true,
                Message = "PAYE Rates Retrieved"
            };
        }

        public async Task<BaseResponse> UpdatePAYE(UpdatePAYEDto updatePAYE)
        {
            var paye = await _payeRepo.GetPAYE(updatePAYE.Id);
            if (paye == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to retrieve PAYE Rate",
                    Success = false
                };
            }
            paye.EmployeeType = updatePAYE.EmployeeType;
            paye.PAYERate = updatePAYE.PAYERate;
            await _payeRepo.UpdateAsync(paye);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = paye.Id,
                Entity = Entities.Enums.EntityType.PAYE,
                Details = $"Paye Rate for {paye.EmployeeType} was updated",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "PAYE Rate Updated",
                Success = true
            };
        }
        public GetPAYEDto GetPAYEDetails(PAYE x)
        {
            return new GetPAYEDto()
            {
                Id = x.Id,
                EmployeeType = x.EmployeeType,
                PAYERate = x.PAYERate
            };
        }
    }
}
