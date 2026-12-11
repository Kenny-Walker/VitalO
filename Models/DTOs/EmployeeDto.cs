using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateEmployeeDto
    {
        public CreateUserDto CreateUserDto { get; set; }
        public EmployeeType EmployeeType { get; set; }

    }
    public class UpdateEmployeeDto
    {
        public int Id { get; set; }
        public UpdateUserDto UpdateUserDto { get; set; }
        public EmployeeType EmployeeType { get; set; }
    }
    public class PromoteEmployeeDto
    {
        public int Id { get; set; }
        public EmployeeType EmployeeType { get; set; }
    }
    public class UpdateEmployeePasswordDto
    {
        public int Id { get; set; }
        public ResetPasswordDto UpdateUserPasswordDto { get; set; }
    }
    public class GetEmployeeDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public int? StoreId { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public DateOnly EmployedOn { get; set; }
        public bool isFired { get; set; }
        public DateOnly? TeminationDate { get; set; }
        public int? EmployeeAccountId { get; set; }
        public GetEmployeeAccountDto EmployeeAccount { get; set; }
        public GetSalaryDto Salary { get; set; }
    }
    public class EmployeeResponse : BaseResponse
    {
        public List<GetEmployeeDto> Data { get; set; } = new List<GetEmployeeDto>();
    }
    public class SingleEmployeeResponse : BaseResponse
    {
        public GetEmployeeDto Data { get; set; } = new GetEmployeeDto();
    }

}
