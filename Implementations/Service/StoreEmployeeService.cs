using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class StoreEmployeeService : IStoreEmployeeService
    {
        IStoreEmployeeRepo _storeEmployeeRepo;
        IStoreRepo _storeRepo;
        IEmployeeRepo _employeeRepo;
        INotificationRepo _notificationRepo;
        public StoreEmployeeService(IStoreEmployeeRepo storeEmployeeRepo, IStoreRepo storeRepo, IEmployeeRepo employeeRepo, INotificationRepo notificationRepo)
        {
            _storeEmployeeRepo = storeEmployeeRepo;
            _storeRepo = storeRepo;
            _employeeRepo = employeeRepo;
            _notificationRepo = notificationRepo;
        }
        public async Task<BaseResponse> AddStoreEmployee(AssignStoreEmployeeDto assignEmployee)
        {
            var employee = await _employeeRepo.GetEmployee(assignEmployee.EmployeeId);
            var store = await _storeRepo.GetStoreById(assignEmployee.StoreId);
            if (store == null || employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to Add Store Employee",
                    Success = false,
                };
            }
            employee.StoreId = store.Id;
            await _employeeRepo.UpdateAsync(employee);
            var storeEmployee = new StoreEmployee()
            {
                StoreId = assignEmployee.StoreId,
                EmployeeId = assignEmployee.EmployeeId,
            };
            await _storeEmployeeRepo.CreateAsync(storeEmployee);
            var notification = new Notification()
            {
                UserId = employee.UserId,
                EntityId = employee.User.Id,
                Entity = Entities.Enums.EntityType.Employee,
                Details = $"You've been assigned to {store.StoreName} as a {employee.EmployeeType}"
            };
            await _notificationRepo.CreateAsync(notification);
            var Storenotification = new Notification()
            {
                UserId = null,
                EntityId = store.Id,
                Entity = Entities.Enums.EntityType.Store,
                Details = $"{employee.User.FirstName} {employee.User.LastName} has been assigned to {store.StoreName} as a {employee.EmployeeType}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            { 
                Message = "Employee Added to Store",
                Success = true
            };

        }

        public async Task<StoreEmployeeResponse> GetStoreEmployees(int StoreId)
        {
            var storeEmployees = await _storeEmployeeRepo.GetStoreEmployee(StoreId);
            if (storeEmployees == null)
            {
                return new StoreEmployeeResponse
                {
                    Data = null,
                    Success = false,
                    Message = "Store Employees not found"
                };
            }
            var storeEmployeeList = new List<GetStoreEmployeeDto>();
            foreach (var x in storeEmployees) storeEmployeeList.Add(GetStoreEmployeeDetails(x));
            return new StoreEmployeeResponse
            {
                Data = storeEmployeeList,
                Success = true,
                Message = "Employees Retrieved"
            };
        }
        public GetStoreEmployeeDto GetStoreEmployeeDetails(StoreEmployee x)
        {
            return new GetStoreEmployeeDto()
            {
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Id,
                    StoreName =x.Store.StoreName,
                    State = x.Store.State,
                    City = x.Store.City,
                    Address = x.Store.Address,
                    Latitude = x.Store.Latitude,
                    Longitude = x.Store.Longitude,
                    QRCode = x.Store.QRCode,
                },
                EmployeeId = x.EmployeeId,
                Employee = new GetEmployeeDto()
                {
                    Id = x.Id,
                    EmployeeType = x.Employee.EmployeeType,
                    StoreId = x.Employee.StoreId,
                    UserId = x.Employee.UserId,
                    User = new GetUserDto()
                    {
                        FirstName = x.Employee.User.FirstName,
                        LastName = x.Employee.User.LastName,
                        Email = x.Employee.User.Email,
                        Picture = x.Employee.User.Picture,
                        PhoneNumber = x.Employee.User.PhoneNumber,
                    },
                    EmployedOn = x.Employee.EmployedOn,
                    isFired = x.Employee.isFired,
                    TeminationDate = x.Employee.TeminationDate,
                    EmployeeAccountId = x.Employee.EmployeeAccountId,
                    EmployeeAccount = new GetEmployeeAccountDto()
                    {
                        Id = x.Employee.EmployeeAccount.Id,
                        EmployeeId = x.Employee.EmployeeAccount.EmployeeId,
                        AccountName = x.Employee.EmployeeAccount.AccountName,
                        BankName = x.Employee.EmployeeAccount.BankName,
                        AccountNumber = x.Employee.EmployeeAccount.AccountNumber,
                    },
                    Salary = new GetSalaryDto()
                    {
                        EmployeeId = x.Employee.Salary.EmployeeId,
                        PAYEId = x.Employee.Salary.PAYEId,
                        PAYE = new GetPAYEDto()
                        {
                            Id = x.Employee.Salary.PAYE.Id,
                            EmployeeType = x.Employee.Salary.PAYE.EmployeeType,
                            PAYERate = x.Employee.Salary.PAYE.PAYERate,
                        },
                        SalaryAmount = x.Employee.Salary.SalaryAmount,
                        PAYETax = x.Employee.Salary.PAYETax,
                        NETpay = x.Employee.Salary.NETpay,
                    }
                },
                
            };
        }
    }
}
