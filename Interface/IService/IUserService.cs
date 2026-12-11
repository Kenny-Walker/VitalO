using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IUserService
    {
        Task<UserLoginResponse> Login(string email, string password);
        Task<BaseResponse> DeleteUser(int Id);
    }
}
