using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Message]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        IMessageService _MessageService;
        public MessageController(IMessageService MessageService)
        {
            _MessageService = MessageService;
        }

        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] CreateMessageDto createMessage)
        {
            var Message = await _MessageService.CreateMessage(createMessage); return Ok(Message);
        }

        [HttpPost("UpdateMessage")]
        public async Task<IActionResult> UpdateMessage([FromBody] UpdateMessageDto updateMessage)
        {
            var Message = await _MessageService.EditMessage(updateMessage); return Ok(Message);
        }

        [HttpDelete("DeleteMessage")]
        public async Task<IActionResult> DeleteMessage(int Id)
        {
            var Message = await _MessageService.DeleteMessage(Id); return Ok(Message);
        }
    }
}
