using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Complaint]")]
    [ApiController]
    public class ComplaintController : ControllerBase
    {
        IComplaintService _ComplaintService;
        public ComplaintController(IComplaintService ComplaintService)
        {
            _ComplaintService = ComplaintService;
        }

        [HttpPost("AddComplaint")]
        public async Task<IActionResult> AddComplaint([FromBody] FileComplaintDto fileComplaint)
        {
            var Complaint = await _ComplaintService.FileComplaint(fileComplaint); return Ok(Complaint);
        }

        [HttpPost("ResolveComplaint")]
        public async Task<IActionResult> UpdateComplaint([FromBody] ResolveComplaintDto resolveComplaint)
        {
            var Complaint = await _ComplaintService.ResolveComplaint(resolveComplaint); return Ok(Complaint);
        }

        [HttpGet("GetUserComplaint")]
        public async Task<IActionResult> GetUserComplaints(int UserId)
        {
            var Complaint = await _ComplaintService.GetComplaintsByUserId(UserId); return Ok(Complaint);
        }
        [HttpGet("GetComplaints")]
        public async Task<IActionResult> GetComplaints()
        {
            var Complaint = await _ComplaintService.GetAllComplaints(); return Ok(Complaint);
        }
    }
}
