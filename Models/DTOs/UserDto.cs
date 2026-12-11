using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserType UserType { get; set; }
    }
    public class UpdateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public IFormFile? Picture { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class GetUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? Picture { get; set; }
        public string? PhoneNumber { get; set; }
        public UserType UserType { get; set; }
        public string PassCode { get; set; }
    }
    public class Login
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class Delete
    {
        public int Id { get; set; }
        public string PassCode { get; set; }
    }
    public class AddPasscodeDto
    {
        public int Id { get; set; }
        public string PassCode { get; set; }
    }
    public class UserLoginResponse : BaseResponse
    {
        public string token { get; set; }
        public GetUserDto Data { get; set; }

    }
    public class UserResponse : BaseResponse
    {
        public List<GetUserDto> Data { get; set; } = new List<GetUserDto>();
    }
    public class ResetPasswordDto
    {
        public string Token { get; set; }
        public string Password { get; set; }
    }
}



