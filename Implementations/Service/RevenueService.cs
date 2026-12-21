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
            var now = DateTime.UtcNow;
            var globalToday = DateOnly.FromDateTime(now);
            var (startDate, endDate, quarter) = GetQuarterRange(globalToday);

            var quarterIncome = await _incomeRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate);
            var quarterExpenses = await _expenseRepo.GetAllAsync(x => x.Date >= startDate && x.Date <= endDate);
            var yearRevenues = await _revenueRepo.GetAllAsync(x => x.Date.Year == globalToday.Year);

            if (quarterIncome == null || quarterExpenses == null || yearRevenues == null)
            {
                return new BaseResponse
                {
                    Message = "Failed To Compute Revenue",
                    Success = false
                };
            }

            double totalQuarterIncome = quarterIncome.Sum(x => x.IncomeMonth);
            double totalQuarterExpenses = quarterExpenses.Sum(x => x.ExpenseToday);
            double quarterlyNetRevenue = totalQuarterIncome - totalQuarterExpenses;

            // Optional: compute year-to-date revenue cleanly from records in the current year
            var yearStart = new DateOnly(globalToday.Year, 1, 1);
            var ytdIncome = await _incomeRepo.GetAllAsync(x => x.Date >= yearStart && x.Date <= endDate);
            var ytdExpenses = await _expenseRepo.GetAllAsync(x => x.Date >= yearStart && x.Date <= endDate);
            double yearlyNetRevenue = (ytdIncome?.Sum(x => x.IncomeMonth) ?? 0d) - (ytdExpenses?.Sum(x => x.ExpenseToday) ?? 0d);

            // Check if a record for this quarter already exists (e.g., months in the same quarter)
            var existingQuarterRevenue = yearRevenues.FirstOrDefault(r =>
                GetQuarterRange(r.Date).Quarter == quarter);

            if (existingQuarterRevenue != null)
            {
                existingQuarterRevenue.MonthlyRevenue = quarterlyNetRevenue; // or QuarterlyRevenue if renamed
                existingQuarterRevenue.YearlyRevenue = yearlyNetRevenue;
                existingQuarterRevenue.Date = globalToday;
                await _revenueRepo.UpdateAsync(existingQuarterRevenue);
            }
            else
            {
                var revenue = new Revenue
                {
                    MonthlyRevenue = quarterlyNetRevenue,
                    YearlyRevenue = yearlyNetRevenue,
                    StartDate = startDate,
                    EndDate = endDate,
                    Date = globalToday,
                    Quarter = quarter
                };

                await _revenueRepo.CreateAsync(revenue);

                var notification = new Notification
                {
                    UserId = null,
                    EntityId = revenue.Id,
                    Entity = Entities.Enums.EntityType.Revenue,
                    Details = $"Revenue for {quarter} {globalToday.Year} generated"
                };
                await _notificationRepo.CreateAsync(notification);
            }

            return new BaseResponse
            {
                Message = "Revenue Computed",
                Success = true
            };
        }
        private static (DateOnly StartDate, DateOnly EndDate, string Quarter) GetQuarterRange(DateOnly date)
        {
            int year = date.Year;
            (int startMonth, int endMonth, string quarter) = ((date.Month - 1) / 3) switch
            {
                0 => (1, 3, "Q1"),
                1 => (4, 6, "Q2"),
                2 => (7, 9, "Q3"),
                _ => (10, 12, "Q4")
            };

            var startDate = new DateOnly(year, startMonth, 1);
            int lastDay = DateTime.DaysInMonth(year, endMonth);
            var endDate = new DateOnly(year, endMonth, lastDay);

            return (startDate, endDate, quarter);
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
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Quarter = x.Quarter,
                MonthlyRevenue = x.MonthlyRevenue,
                YearlyRevenue = x.YearlyRevenue,

            };
        }
    }
}
