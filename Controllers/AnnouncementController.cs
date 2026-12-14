using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Announcement]")]
    [ApiController]
    public class AnnouncementController : ControllerBase
    {
        IAnnouncementService _announcementService;
        public AnnouncementController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        [HttpPost("AddAnnouncement")]
        public async Task<IActionResult> AddAnnouncent([FromBody] CreateAnnouncementDto createAnnouncement)
        {
            var announcement = await _announcementService.CreateAnnouncement(createAnnouncement); return Ok(announcement);
        }

        [HttpPost("UpdateAnnouncement")]
        public async Task<IActionResult> UpdateAnnouncent([FromBody] UpdateAnnouncementDto updateAnnouncement)
        {
            var announcement = await _announcementService.UpdateAnnouncement(updateAnnouncement); return Ok(announcement);
        }
        [HttpGet("GetTeamAnnouncements")]
        public async Task<IActionResult> GetTeamAnnouncent(int TeamId)
        {
            var announcement = await _announcementService.GetTeamAnnouncment(TeamId); return Ok(announcement);
        }
    }
}
