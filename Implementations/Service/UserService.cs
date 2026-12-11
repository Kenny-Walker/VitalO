using BCrypt.Net;
using VitalO.Authentication;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class UserService : IUserService
    {
        private IUserRepo _userRepo;
        private IJWTAuthentication _jwtAuthentication;
        public UserService(IUserRepo userRepo, IJWTAuthentication jwtAuthentication)
        {
            _userRepo = userRepo;
            _jwtAuthentication = jwtAuthentication;
        }

        public async Task<UserLoginResponse> Login(string email, string password)
        {
            var user = await _userRepo.GetAsync(x => x.Email == email);
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                var userResponse = new UserLoginResponse()
                {
                    Data = new GetUserDto()
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        UserType = user.UserType,
                        Picture = user.Picture,
                        PhoneNumber = user.PhoneNumber,
                    },
                    Message = "Login Successfull",
                    Success = true,
                };
                userResponse.token = _jwtAuthentication.GenerateToken(userResponse.Data);
                return userResponse;
            }
            return new UserLoginResponse()
            {
                Data = null,
                Success = false,
                Message = "Login Failed"
            };
        }

        public async Task<BaseResponse> DeleteUser(int Id)
        {
            var user = await _userRepo.GetAsync(x => x.Id == Id);
            if (user.IsDeleted == false)
            {
                user.IsDeleted = true;
                await _userRepo.UpdateAsync(user);
            }
            return new BaseResponse()
            {

                Message = "User was Successfully Deleted",
                Success = true,

            };
        }
    }
}
