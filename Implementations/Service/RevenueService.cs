using VitalO.Entities;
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
        IIncomeRepo _incomeRepo;
        IExpenseRepo _expenseRepo;
        INotificationRepo _notificationRepo;
        public RevenueService(IRevenueRepo revenueRepo, IIncomeRepo incomeRepo, IExpenseRepo expenseRepo, INotificationRepo notificationRepo)
        {
            _revenueRepo = revenueRepo;
            _incomeRepo = incomeRepo;
            _expenseRepo = expenseRepo;
            _notificationRepo = notificationRepo;
        }
        public async Task<BaseResponse> CreateRevenue()
        {
            var income = await _incomeRepo.GetAllAsync(x => x.Date.Month == DateTime.UtcNow.Month);
            var expense = await _expenseRepo.GetAllAsync(x => x.Date.Month == DateTime.UtcNow.Month);
            var checkRevenue = await _revenueRepo.GetAllAsync(x => x.Date.Year == DateTime.UtcNow.Year);
            if(income == null || expense == null || checkRevenue == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Compute Revenue",
                    Success = false
                };
            }
            double revenueIncome = 0d;
            double revenueExpenses = 0d;
            foreach(var x in income)
            {
                revenueIncome += x.IncomeMonth;
            }
            foreach (var x in expense)
            {
                revenueExpenses += x.ExpenseToday;
            }
            foreach(var t in checkRevenue)
            {
                if(t.Date.Month == DateTime.UtcNow.Month)
                {
                    t.MonthlyRevenue = revenueIncome - revenueExpenses;
                    t.YearlyRevenue += t.MonthlyRevenue;
                    await _revenueRepo.UpdateAsync(t);
                }
                var revenue = new Revenue()
                {
                    
                    MonthlyRevenue = revenueIncome - revenueExpenses,
                    YearlyRevenue = t.YearlyRevenue + (revenueIncome - revenueExpenses),
                    Date = DateOnly.FromDateTime(DateTime.UtcNow)
                };
                await _revenueRepo.CreateAsync(revenue);
                var notification = new Notification()
                {
                    UserId = null,
                    EntityId = revenue.Id,
                    Entity = Entities.Enums.EntityType.Revenue,
                    Details = $"Revenue for the month of {revenue.Date.Month}, {revenue.Date.Year} generated"
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            {
                Message = "Revenue Computed",
                Success = true
            };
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
