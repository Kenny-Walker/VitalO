using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using VitalO.Models.DTOs;

namespace VitalO.Authentication;
public class JWTAuthentication : IJWTAuthentication
{
    private readonly IConfiguration configuration;
    public JWTAuthentication(IConfiguration configuration)
    {
        this.configuration = configuration;
    }
    public string GenerateToken(GetUserDto getUserDto)
    {
        var jwtSettings = configuration.GetSection("JwtAuthentication");
        var tokenKey = Encoding.ASCII.GetBytes(jwtSettings["Key"]);
        List<Claim> claims = new List<Claim>();
        var tokenHandler = new JwtSecurityTokenHandler();
        claims.Add(new Claim("UserId", getUserDto.Id.ToString()));
        claims.Add(new Claim("Email", getUserDto.Email));
        claims.Add(new Claim("FirstName", getUserDto.FirstName));
        claims.Add(new Claim("LastName", getUserDto.LastName));
        claims.Add(new Claim("UserType", getUserDto.UserType.ToString()));
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
            Subject = new ClaimsIdentity(claims),
            IssuedAt = DateTime.UtcNow,
            Expires = DateTime.UtcNow.AddHours(double.Parse(jwtSettings["ExpiryTime"])),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(tokenKey),
                SecurityAlgorithms.HmacSha256Signature),
            Audience = jwtSettings["Audience"],
            Issuer = "Owner",
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);

    }
}
