using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Card]")]
    [ApiController]
    public class CardController : ControllerBase
    {
        ICardService _cardService;
        public CardController(ICardService cardService)
        {
            _cardService = cardService;
        }

        [HttpPost("AddCard")]
        public async Task<IActionResult> AddCard([FromBody] CreateCardDto addCard)
        {
            var card = await _cardService.AddCard(addCard); return Ok(card);
        }

        [HttpPost("UpdateCard")]
        public async Task<IActionResult>UpdateCard([FromBody] UpdateCardDto updateCard)
        {
            var card = await _cardService.UpdateCard(updateCard); return Ok(card);
        }

        [HttpGet("GetCard")]
        public async Task<IActionResult> GetCard(int UserId)
        {
            var card = await _cardService.GetCard(UserId); return Ok(card);
        }
    }
}
