using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Chat]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        IChatService _ChatService;
        public ChatController(IChatService ChatService)
        {
            _ChatService = ChatService;
        }

        [HttpGet("GetChat")]
        public async Task<IActionResult> GetChat(int UserId)
        {
            var Chat = await _ChatService.GetChatsByUserId(UserId); return Ok(Chat);
        }
    }
}
