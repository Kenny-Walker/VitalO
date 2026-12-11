using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class ExpenseService : IExpenseService
    {
        IExpenseRepo _expenseRepo;
        INotificationRepo _notificationRepo;
        public ExpenseService(IExpenseRepo expenseRepo, INotificationRepo notificationRepo)
        {
            _expenseRepo = expenseRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddExpense(AddExpenseDto addExpense)
        {
            var expense = new Expense()
            {
                StoreId = addExpense.StoreId,
                ExpenseToday = addExpense.ExpenseToday,
                SupplierId = addExpense.SupplierId,
                Description = addExpense.Description,
                Date = addExpense.Date,
            };
            await _expenseRepo.CreateAsync(expense);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = expense.Id,
                Entity = Entities.Enums.EntityType.Expense,
                Details = $"{expense.Description}",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Expense Added",
                Success = true,
            };
        }

        public async Task<BaseResponse> DeleteExpense(int Id)
        {
            var expense = await _expenseRepo.GetAsync(x => x.Id == Id);
            if (expense == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to get expense",
                    Success = false
                };
            }
            expense.IsDeleted = true;
            await _expenseRepo.DeleteAsync(expense);
            var notification = new Notification()
            {
                UserId = null,
                Entity = Entities.Enums.EntityType.Expense,
                EntityId = expense.Id,
                Details = $"Expense from {expense.Store.StoreName} costing #{expense.ExpenseToday} was deleted",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Expense Deleted",
                Success = true
            };

        }

        public async Task<ExpenseResponse> GetExpenses()
        {
            var expense = await _expenseRepo.GetExpenses();
            if (expense == null)
            {
                return new ExpenseResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Emails",
                    Success = false
                };
            }
            var ExpenseList = new List<GetExpenseDto>();
            foreach (var x in expense) ExpenseList.Add(GetExpenseDetails(x));
            return new ExpenseResponse
            {
                Data = ExpenseList,
                Success = true,
                Message = "Emails Retrieved"
            };
        }

        public async Task<ExpenseResponse> GetStoreExpenses(int StoreId)
        {
            var expense = await _expenseRepo.GetStoreExpenses(StoreId);
            if (expense == null)
            {
                return new ExpenseResponse()
                {
                    Data = null,
                    Message = "Failed to retrieve Emails",
                    Success = false
                };
            }
            var ExpenseList = new List<GetExpenseDto>();
            foreach (var x in expense) ExpenseList.Add(GetExpenseDetails(x));
            return new ExpenseResponse
            {
                Data = ExpenseList,
                Success = true,
                Message = "Emails Retrieved"
            };
        }
        public GetExpenseDto GetExpenseDetails(Expense x)
        {
            return new GetExpenseDto()
            {
                Id = x.Id,
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Store.Id,
                    StoreName = x.Store.StoreName,
                    State = x.Store.State,
                    City = x.Store.City,
                    Address = x.Store.Address,
                    QRCode = x.Store.QRCode
                },
                SupplierId = x.SupplierId,
                Supplier = new GetSupplierDto()
                {
                    Id = x.Supplier.Id,
                    SupplierName = x.Supplier.SupplierName,
                    Address = x.Supplier.Address,
                    Email = x.Supplier.Email,
                    PhoneNumber = x.Supplier.PhoneNumber,
                },
                ExpenseToday = x.ExpenseToday,
                Description = x.Description,
                Date = x.Date,
            };
        }

    }
}
