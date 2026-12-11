using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class MetricService : IMetricService
    {
        IMetricRepo _metricRepo;
        private IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public MetricService(IMetricRepo metricRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _metricRepo = metricRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddMetric(AddMetricDto addMetric)
        {
            var user = await _userRepo.GetAsync(x => x.Id == addMetric.UserId);
            if(user == null)
            {
                return new BaseResponse()
                {
                    Message = "Invalid User",
                    Success = false
                };
            }
            var metric = new Metric()
            {
                UserId = addMetric.UserId,
                Weight = addMetric.Weight,
                Height = addMetric.Height,
                BMI = addMetric.Weight / ((addMetric.Height) * (addMetric.Height))
            };
            await _metricRepo.CreateAsync(metric);
            var notification = new Notification()
            {
                UserId = addMetric.UserId,
                EntityId = metric.Id,
                Entity = Entities.Enums.EntityType.Metric,
                Details = "New Metric Added",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Metrics Created",
                Success = true
            };
        }

        public async Task<MetricResponse> GetAllMetrics()
        {
            var metric = await _metricRepo.GetMetrics();
            if (metric == null)
            {
                return new MetricResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve metrics",
                    Success = false
                };
            }
            var MetricList = new List<GetMetricDto>();
            foreach (var x in metric) MetricList.Add(GetMetricDetails(x));
            return new MetricResponse
            {
                Data = MetricList,
                Success = true,
                Message = "Metrics Retrieved"
            };
        }

        public async Task<MetricResponse> GetUserMetrics(int UserId)
        {
            var metric = await _metricRepo.GetUserMetrics(UserId);
            if (metric == null)
            {
                return new MetricResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve metrics",
                    Success = false
                };
            }
            var MetricList = new List<GetMetricDto>();
            foreach (var x in metric) MetricList.Add(GetMetricDetails(x));
            return new MetricResponse
            {
                Data = MetricList,
                Success = true,
                Message = "Metrics Retrieved"
            };
        }
        public GetMetricDto GetMetricDetails(Metric x)
        {
            return new GetMetricDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    UserType = x.User.UserType,
                    PhoneNumber = x.User.PhoneNumber,

                },
                Height = x.Height,
                Weight = x.Weight,
                BMI = x.BMI,
                Date = x.Date
            };
        }
    }
}
