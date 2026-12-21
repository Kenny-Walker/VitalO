using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VitalO.Entities.Identity;
using VitalO.Implementations.Service;

namespace VitalO.Controllers
{
    [ApiController]
    [Authorize]
    public sealed class WorkerChatAiController(IWorkerChatAiService workerChatAiService) : ControllerBase
    {
        public sealed record WorkerAiPromptRequest(string Prompt, int? ModelId = null);
        [HttpPost("chats/{workerChatId:int}/prompt")]
        public async Task<IActionResult> PromptDirectChat(
            int workerChatId,
            [FromBody] WorkerAiPromptRequest request,
            CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized();

            var reply = await workerChatAiService.PromptInWorkerChatAsync(
                workerChatId, userId, request.Prompt, request.ModelId, ct);

            return Ok(new
            {
                reply.Id,
                reply.WorkerChatId,
                reply.PreviousMessageId,
                reply.ModelId,
                reply.SenderId,
                reply.ReceiverId,
                reply.Info,
                reply.Time
            });
        }

        [HttpPost("team-chats/{workerTeamChatId:int}/prompt")]
        public async Task<IActionResult> PromptTeamChat(
            int workerTeamChatId,
            [FromBody] WorkerAiPromptRequest request,
            CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
                return BadRequest();

            var reply = await workerChatAiService.PromptInWorkerTeamChatAsync(
                workerTeamChatId, userId, request.Prompt, request.ModelId, ct);

            return Ok(new
            {
                reply.Id,
                reply.WorkerChatId,
                reply.PreviousMessageId,
                reply.ModelId,
                reply.SenderId,
                reply.ReceiverId,
                reply.Info,
                reply.Time
            });
        }

        private bool TryGetUserId(out int userId)
        {
            string? raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue("sub");
            return int.TryParse(raw, out userId);
        }
    }
}