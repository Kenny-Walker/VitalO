using VitalO.Entities;
using VitalO.Entities.Finance;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class SalaryService : ISalaryService
    {
        ISalaryRepo _salaryRepo;
        INotificationRepo _notificationRepo;
        IEmployeeRepo _employeeRepo;
        public SalaryService(ISalaryRepo salaryRepo, INotificationRepo notificationRepo, IEmployeeRepo employeeRepo)
        {
            _salaryRepo = salaryRepo;
            _notificationRepo = notificationRepo;
            _employeeRepo = employeeRepo;
        }

        public async Task<BaseResponse> AddSalary(AddSalaryDto addSalary)
        {
            var employee = await _employeeRepo.GetEmployee(addSalary.EmployeeId);
            if(employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Retrieve Employee",
                    Success = false
                };
            }
            var salary = new Salary()
            {
                EmployeeId = addSalary.EmployeeId,
                PAYEId = addSalary.PAYEId,
                SalaryAmount = addSalary.SalaryAmount,
            };
            await _salaryRepo.CreateAsync(salary);
            var notifiaction = new Notification()
            {
                UserId = null,
                EntityId = salary.Id,
                Entity = Entities.Enums.EntityType.Salary,
                Details = $"Salary allocated to {employee.User.FirstName} {employee.User.LastName}"
            };
            await _notificationRepo.CreateAsync(notifiaction);
            var EmployeeNotifiaction = new Notification()
            {
                UserId = employee.User.Id,
                EntityId = salary.Id,
                Entity = Entities.Enums.EntityType.User,
                Details = $"Salary allocated to {employee.User.FirstName} {employee.User.LastName}"
            };
            await _notificationRepo.CreateAsync(EmployeeNotifiaction);
            return new BaseResponse()
            {
                Message = "Salary Allocated",
                Success = true
            };
        }

        public async Task<BaseResponse> UpdateSalary(UpdateSalaryDto updateSalary)
        {
            var salary = await _salaryRepo.GetSalary(updateSalary.EmployeeId);
            var employee = await _employeeRepo.GetEmployee(updateSalary.EmployeeId);
            if (salary == null || employee == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed To Retrieve Salary",
                    Success = false
                };
            }
            salary.PAYEId = updateSalary.PAYEId;
            salary.SalaryAmount = updateSalary.SalaryAmount;
            await _salaryRepo.UpdateAsync(salary);
            var notifiaction = new Notification()
            {
                UserId = null,
                EntityId = salary.Id,
                Entity = Entities.Enums.EntityType.Salary,
                Details = $"Salary allocated to {employee.User.FirstName} {employee.User.LastName}"
            };
            await _notificationRepo.CreateAsync(notifiaction);
            var EmployeeNotifiaction = new Notification()
            {
                UserId = employee.User.Id,
                EntityId = salary.Id,
                Entity = Entities.Enums.EntityType.User,
                Details = $"Salary allocated to {employee.User.FirstName} {employee.User.LastName}"
            };
            await _notificationRepo.CreateAsync(EmployeeNotifiaction);
            return new BaseResponse()
            {
                Message = "Salary Updated",
                Success = true
            };
        }
    }
}
