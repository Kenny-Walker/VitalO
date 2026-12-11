using BCrypt.Net;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class EmployeeService : IEmployeeService
    {
        private IUserRepo _userRepo;
        IEmployeeRepo _EmployeeRepo;
        IEmployeeAccountRepo _employeeAccountRepo;
        INotificationRepo _notificationRepo;

        public EmployeeService(IUserRepo userRepo, IEmployeeRepo EmployeeRepo, IEmployeeAccountRepo employeeAccountRepo, INotificationRepo notificationRepo)
        {
            _userRepo = userRepo;
            _EmployeeRepo = EmployeeRepo;
            _employeeAccountRepo = employeeAccountRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> CreateEmployee(CreateEmployeeDto createEmployee)
        {
            var Employee = await _EmployeeRepo.GetAsync(a => a.User.Email == createEmployee.CreateUserDto.Email);
            if (Employee != null)
            {
                return new BaseResponse()
                {
                    Message = "Employee Already Exists",
                    Success = false,
                };
            }
            var user = new User
            {
                FirstName = createEmployee.CreateUserDto.FirstName,
                LastName = createEmployee.CreateUserDto.LastName,
                Email = createEmployee.CreateUserDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(createEmployee.CreateUserDto.Password),
                UserType = UserType.Employee,
            };
            await _userRepo.CreateAsync(user);
            var employees = new Employee()
            {
                UserId = user.Id,
                EmployeeType = createEmployee.EmployeeType,
            };
            await _EmployeeRepo.CreateAsync(employees);
            var employeeAccount = new EmployeeAccount()
            {
                EmployeeId = employees.Id,
            };
            await _employeeAccountRepo.CreateAsync(employeeAccount);
            var notification = new Notification()
            {
                UserId = user.Id,
                Details = $"Welcome to VitalO {user.FirstName} {user.LastName}",
                EntityId = user.Id,
                Entity = EntityType.User,
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse
            {
                Message = "Employee Added",
                Success = true,
            };
        }

        public async Task<EmployeeResponse> GetAllEmployees()
        {
            var Employees = await _EmployeeRepo.GetAllEmployees();
            if (Employees == null)
            {
                return new EmployeeResponse
                {
                    Data = null,
                    Success = false,
                    Message = "Employees not found"
                };
            }
            var EmployeeList = new List<GetEmployeeDto>();
            foreach (var x in Employees) EmployeeList.Add(GetEmployeeDetails(x));
            return new EmployeeResponse
            {
                Data = EmployeeList,
                Success = true,
                Message = "Employees Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateEmployee(UpdateEmployeeDto updateEmployee)
        {
            var Employee = await _EmployeeRepo.GetEmployee(updateEmployee.Id);
            if (Employee == null)
            {
                return new BaseResponse
                {
                    Message = "Employee Not Found",
                    Success = false,
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Employee\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateEmployee.UpdateUserDto.Picture != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateEmployee.UpdateUserDto.Picture.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateEmployee.UpdateUserDto.Picture.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var ms = new MemoryStream())
                    {
                        await updateEmployee.UpdateUserDto.Picture.CopyToAsync(ms);
                        byte[] imageBytes = ms.ToArray();
                        string base64String = Convert.ToBase64String(imageBytes);
                        imagePath = base64String;
                    }
                }
            }
            Employee.User.FirstName = updateEmployee.UpdateUserDto.FirstName;
            Employee.User.LastName = updateEmployee.UpdateUserDto.LastName;
            Employee.User.Email = updateEmployee.UpdateUserDto.Email;
            Employee.User.Picture = imagePath;
            Employee.User.PhoneNumber = updateEmployee.UpdateUserDto.PhoneNumber;
            await _EmployeeRepo.UpdateAsync(Employee);
            return new BaseResponse
            {
                Message = "Employee updated successfully",
                Success = true,
            };
        }

        public async Task<BaseResponse> GetEmployeeByUserId(int UserId)
        {
            var Employees = await _EmployeeRepo.GetEmployeeByUserId(UserId);
            if(Employees == null)
            {
                return new SingleEmployeeResponse()
                {
                    Data = null,
                    Message = "User does not exist",
                    Success = false
                };
            }
            return new SingleEmployeeResponse()
            {
                Data = GetEmployeeDetails(Employees),
                Success = true,
                Message = "Employee Retrieved Successfully"
            };
        }

        public async Task<BaseResponse> UpdatePassword(UpdateEmployeePasswordDto resetEmployeePassword)
        {
            var Employee = await _EmployeeRepo.GetEmployee(resetEmployeePassword.Id);
            if (Employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Employee does not exist",
                    Success = false
                };
            }
            Employee.User.Password = BCrypt.Net.BCrypt.HashPassword(resetEmployeePassword.UpdateUserPasswordDto.Password);
            await _EmployeeRepo.UpdateAsync(Employee);
            return new BaseResponse()
            {
                Success = true,
                Message = "Password Updated Successfully"
            };
        }
        public async Task<BaseResponse> FireEmployee(int Id)
        {
            var Employee = await _EmployeeRepo.GetEmployee(Id);
            if (Employee == null)
            {
                return new BaseResponse
                {
                    Message = "Employee Not Found",
                    Success = false,
                };
            }
            Employee.isFired = true;
            Employee.TeminationDate = DateOnly.FromDateTime(DateTime.UtcNow);
            await _EmployeeRepo.UpdateAsync(Employee);
            var notification = new Notification()
            {
                UserId = Employee.UserId,
                EntityId = Employee.UserId,
                Entity = EntityType.User,
                Details = $"Termination Notice: We regret to inform you {Employee.User.FirstName} {Employee.User.LastName} have been fired"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse
            {
                Message = "Employee Fired",
                Success = true,
            };
        }
        public GetEmployeeDto GetEmployeeDetails(Employee x)
        {
            return new GetEmployeeDto()
            {
                Id = x.Id,
                EmployeeType = x.EmployeeType,
                StoreId = x.StoreId,
                UserId = x.UserId,
                User = new GetUserDto()
                {
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber,
                },
                EmployedOn = x.EmployedOn,
                isFired = x.isFired,
                TeminationDate = x.TeminationDate,
                EmployeeAccountId = x.EmployeeAccountId,
                EmployeeAccount = new GetEmployeeAccountDto()
                {
                    Id = x.EmployeeAccount.Id,
                    EmployeeId = x.EmployeeAccount.EmployeeId,
                    AccountName = x.EmployeeAccount.AccountName,
                    BankName = x.EmployeeAccount.BankName,
                    AccountNumber = x.EmployeeAccount.AccountNumber,
                },
                Salary = new GetSalaryDto()
                {
                    EmployeeId = x.Salary.EmployeeId,
                    PAYEId = x.Salary.PAYEId,
                    PAYE = new GetPAYEDto()
                    {
                        Id = x.Salary.PAYE.Id,
                        EmployeeType = x.Salary.PAYE.EmployeeType,
                        PAYERate = x.Salary.PAYE.PAYERate,
                    },
                    SalaryAmount = x.Salary.SalaryAmount,
                    PAYETax = x.Salary.PAYETax,
                    NETpay = x.Salary.NETpay,
                }
            };
        }
    }
    
}
