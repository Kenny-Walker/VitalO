using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateCardDto
    {
        public int UserId { get; set; }
        public string? CardNumber { get; set; }
        public string? CVV { get; set; }
        public string? MY { get; set; }
    }
    public class UpdateCardDto
    {
        public int UserId { get; set; }
        public string? CardNumber { get; set; }
        public string? CVV { get; set; }
        public string? MY { get; set; }
        public string PassCode { get; set; }
    }
    public class GetCardDto
    {
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public string? CardNumber { get; set; }
        public string? CVV { get; set; }
        public string? MY { get; set; }
    }
    public class CardResponse : BaseResponse
    {
        public GetCardDto Data { get; set; } = new GetCardDto();
    }

}
