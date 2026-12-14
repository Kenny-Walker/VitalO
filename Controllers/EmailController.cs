using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Email]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        IEmailService _EmailService;
        public EmailController(IEmailService EmailService)
        {
            _EmailService = EmailService;
        }

        [HttpPost("AddEmail")]
        public async Task<IActionResult> AddEmail([FromBody] CreateEmailDto createEmail)
        {
            var Email = await _EmailService.CreateEmail(createEmail); return Ok(Email);
        }

        [HttpPost("SendEmail")]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailDto sendEmail)
        {
            var Email = await _EmailService.SendEmail(sendEmail); return Ok(Email);
        }

        [HttpPost("GetEmails")]
        public async Task<IActionResult> GetEmail()
        {
            var Email = await _EmailService.GetAllEmails(); return Ok(Email);
        }
    }
}
