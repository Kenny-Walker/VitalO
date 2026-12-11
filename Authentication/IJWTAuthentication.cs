using System.Security.Claims;
using System.Text;
using VitalO.Models.DTOs;

namespace VitalO.Authentication;

public interface IJWTAuthentication
{
    string GenerateToken(GetUserDto getUserDto);
}
