using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateCustomerDto
    {  
        public CreateUserDto CreateUserDto { get; set; }
    }
    public class UpdateCustomerDto
    {
        public int UserId { get; set; }
        public UpdateUserDto UpdateUserDto { get; set; }
    }
    public class UpdateCustomerPasswordDto
    {
        public int UserId { get; set; }
        public ResetPasswordDto UpdateUserPasswordDto { get; set; }
    }
    public class GetCustomerDto
    {
        public int Id { get; set; }
        public GetUserDto User { get; set; }
        public CustomerStatus Status { get; set; }
        public string? NIN { get; set; }
    }
    public class VerifyCustomerDto
    {
        public int UserId { get; set; }
        public string NIN { get; set; }
    }
    public class CustomerResponse : BaseResponse
    {
        public List<GetCustomerDto> Data { get; set; } = new List<GetCustomerDto>();
    }
    public class SingleCustomerResponse : BaseResponse
    {
        public GetCustomerDto Data { get; set; } = new GetCustomerDto();
    }
}
