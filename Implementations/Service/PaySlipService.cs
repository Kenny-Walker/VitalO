using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class PaySlipService : IPaySlipService
    {
        IPaySlipRepo _slipRepo;
        IEmployeeRepo _employeeRepo;
        INotificationRepo _notificationRepo;
        public PaySlipService(IPaySlipRepo slipRepo, IEmployeeRepo employeeRepo, INotificationRepo notificationRepo)
        {
            _slipRepo = slipRepo;
            _employeeRepo = employeeRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> CreatePaySlips()
        {
            var employee = await _employeeRepo.GetAllAsync(x => x.isFired == false);
            if(employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Get Employees",
                    Success = false
                };
            }
            foreach(var s in employee)
            {
                var payslip = new PaySlip()
                {
                    EmployeeId = s.Id,
                    DatePaid = DateOnly.FromDateTime(DateTime.UtcNow),
                    DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)),
                };
                await _slipRepo.CreateAsync(payslip);
                var notification = new Notification()
                {
                    UserId = s.UserId,
                    EntityId = payslip.Id,
                    Entity = Entities.Enums.EntityType.PaySlip,
                    Details = "Salary Paid",
                };
                await _notificationRepo.CreateAsync(notification);
            }
            return new BaseResponse()
            {
                Message = "Pay Slips Sent",
                Success = true
            };
        }
        public async Task<PaySlipResponse> GetAllPaySlips()
        {
            var slip = await _slipRepo.GetPaySlips();
            if (slip == null)
            {
                return new PaySlipResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Pay Slips",
                    Success = false
                };
            }
            var slipList = new List<GetPaySlipDto>();
            foreach (var x in slip) slipList.Add(GetPaySlipDetails(x));
            return new PaySlipResponse
            {
                Data = slipList,
                Success = true,
                Message = "Pay Slips Retrieved"
            };
        }

        public async Task<PaySlipResponse> GetEmployeePaySlips(int EmployeeId)
        {
            var slip = await _slipRepo.GetEmployeePaySlip(EmployeeId);
            if (slip == null)
            {
                return new PaySlipResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Pay Slips",
                    Success = false
                };
            }
            var slipList = new List<GetPaySlipDto>();
            foreach (var x in slip) slipList.Add(GetPaySlipDetails(x));
            return new PaySlipResponse
            {
                Data = slipList,
                Success = true,
                Message = "Pay Slips Retrieved"
            };
        }
        public GetPaySlipDto GetPaySlipDetails(PaySlip x)
        {
            return new GetPaySlipDto()
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                Employee = new GetEmployeeDto()
                {
                    Id = x.Employee.Id,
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
                }
            };
        }
    }
}
