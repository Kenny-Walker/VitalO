using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateOwnerDto
    {
        public CreateUserDto CreateUserDto { get; set; }

    }
    public class UpdateOwnerDto
    {
        public int UserId { get; set; }
        public UpdateUserDto UpdateUserDto { get; set; }
    }
    public class UpdateOwnerPasswordDto
    {
        public int Id { get; set; }
        public string Password { get; set; }
    }
    public class GetOwnerDto
    {
        public int Id { get; set; }
        public GetUserDto User { get; set; }
    }
    public class OwnerResponse : BaseResponse
    {
        public List<GetOwnerDto> Data { get; set; } = new List<GetOwnerDto>();
    }
    public class SingleOwnerResponse : BaseResponse
    {
        public GetOwnerDto Data { get; set; } = new GetOwnerDto();
    }
}
