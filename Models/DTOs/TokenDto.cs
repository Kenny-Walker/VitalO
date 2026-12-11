using VitalO.Entities.Enums;

namespace VitalO.Models.DTOs
{
    public class CreateTokenDto
    {
        public int UserId { get; set; }
        public string TokenKey { get; set; }
        public DateTime StartTIme { get; set; }
        public DateTime EndTIme { get; set; }
        public TokenPass Key { get; set; }
    }
    public class GetTokenDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public string TokenKey { get; set; }
        public DateTime StartTIme { get; set; }
        public DateTime EndTIme { get; set; }
        public TokenPass Key { get; set; }
    }
    public class TokenResponse : BaseResponse
    {
        public List<GetTokenDto> Data { get; set; } = new List<GetTokenDto>();
    }
    public class SingleTokenResponse : BaseResponse
    {
        public GetTokenDto Data { get; set; } = new GetTokenDto();
    }
}
