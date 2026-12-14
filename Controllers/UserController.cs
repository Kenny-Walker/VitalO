using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[User]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService _UserService;
        public UserController(IUserService UserService)
        {
            _UserService = UserService;
        }

        [HttpDelete("DeleteProfile")]
        public async Task <IActionResult> Delete(int id)
        {
            var User = await _UserService.DeleteUser(id); return Ok(User);
        }
        [HttpGet("Login")]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            var User = await _UserService.Login(Email, Password); return Ok(User);
        }

    }
}
