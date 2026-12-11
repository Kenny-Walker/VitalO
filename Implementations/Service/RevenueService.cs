using VitalO.Entities.Finance;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class RevenueService : IRevenueService
    {
        IRevenueRepo _revenueRepo;
        public RevenueService(IRevenueRepo revenueRepo)
        {
            _revenueRepo = revenueRepo;
        }

        public async Task<RevenueResponse> GetRevenues()
        {
            var revenue = await _revenueRepo.GetRevenues();
            if (revenue == null)
            {
                return new RevenueResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Revenues",
                    Success = false
                };
            }
            var revenueList = new List<GetRevenueDto>();
            foreach (var x in revenue) revenueList.Add(GetRevenueDetails(x));
            return new RevenueResponse
            {
                Data = revenueList,
                Success = true,
                Message = "Revenues Retrieved"
            };
        }
        public GetRevenueDto GetRevenueDetails(Revenue x)
        {
            return new GetRevenueDto()
            {
                Date = x.Date,
                MonthlyRevenue = x.MonthlyRevenue,
                YearlyRevenue = x.YearlyRevenue,

            };
        }
    }
}
