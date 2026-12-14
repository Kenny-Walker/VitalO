using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Meeting]")]
    [ApiController]
    public class MeetingController : ControllerBase
    {
        IMeetingService _MeetingService;
        public MeetingController(IMeetingService MeetingService)
        {
            _MeetingService = MeetingService;
        }

        [HttpPost("CreateMeeting")]
        public async Task<IActionResult> CreateMeeting([FromBody] CreateMeetingDto createMeeting)
        {
            var Meeting = await _MeetingService.CreateMeeting(createMeeting); return Ok(Meeting);
        }

        [HttpPost("UpdateMeeting")]
        public async Task<IActionResult> UpdateMeeting([FromBody] UpdateMeetingDto updateMeeting)
        {
            var Meeting = await _MeetingService.UpdateMeeting(updateMeeting); return Ok(Meeting);
        }

        [HttpGet("GetTeamMeetings")]
        public async Task<IActionResult> GetTeamMeetings(int TeamId)
        {
            var Meeting = await _MeetingService.GetTeamMeeting(TeamId); return Ok(Meeting);
        }
    }
}
