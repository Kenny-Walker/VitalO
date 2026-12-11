using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class BioDataService : IBioDataService
    {
        IBioDataRepo _bioDataRepo;
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public BioDataService(IBioDataRepo bioDataRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _bioDataRepo = bioDataRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddBioData(AddBioData createBioData)
        {
            var user = await _userRepo.GetAsync(x => x.Id == createBioData.UserId);
            if (user == null)
            {
                return new BaseResponse()
                {
                    Message = "User Not Found",
                    Success = false
                };
            }
            var bioData = new BioData()
            {
                UserId = createBioData.UserId,
                Systolic = createBioData.Systolic,
                Diastolic = createBioData.Diastolic,
                HeartRate = createBioData.HeartRate,
                OxygenSaturation = createBioData.OxygenSaturation,
            };
            await _bioDataRepo.CreateAsync(bioData);
            var notification = new Notification()
            {
                UserId = createBioData.UserId,
                EntityId = bioData.Id,
                Entity = Entities.Enums.EntityType.BioData,
                Details = "New BioData Added"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "New BioDataAdded",
                Success = true
            };
        }

        public async Task<BioDataResponse> GetUserBioData(int userId)
        {
            var bioData = await _bioDataRepo.GetUserBioData(userId);
            if (bioData == null)
            {
                return new BioDataResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve User Bio Data",
                    Success = false
                };
            }
            var BioDataList = new List<GetBioDataDto>();
            foreach (var x in bioData) BioDataList.Add(GetBioDataDetails(x));
            return new BioDataResponse
            {
                Data = BioDataList,
                Success = true,
                Message = "Bio Data Retrieved"
            };
        }
        public GetBioDataDto GetBioDataDetails(BioData c)
        {
            return new GetBioDataDto()
            {
                Id = c.Id,
                UserId = c.UserId,
                User = new GetUserDto()
                {
                    FirstName = c.User.FirstName,
                    LastName = c.User.LastName,
                    Email = c.User.Email,
                    Picture = c.User.Picture,
                    PhoneNumber = c.User.PhoneNumber
                },
                HeartRate = c.HeartRate,
                Diastolic = c.Diastolic,
                Systolic = c.Systolic,
                OxygenSaturation = c.OxygenSaturation,
                Date = c.Date
            };
        }
    }
}
