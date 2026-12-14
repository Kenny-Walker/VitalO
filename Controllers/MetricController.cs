using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Metric]")]
    [ApiController]
    public class MetricController : ControllerBase
    {
        IMetricService _MetricService;
        public MetricController(IMetricService MetricService)
        {
            _MetricService = MetricService;
        }

        [HttpPost("AddMetric")]
        public async Task<IActionResult> CreateMetric([FromBody] AddMetricDto addMetric)
        {
            var Metric = await _MetricService.AddMetric(addMetric); return Ok(Metric);
        }


        [HttpGet("GetUserMetric")]
        public async Task<IActionResult> GetUserMetric(int UserId)
        {
            var Metric = await _MetricService.GetUserMetrics(UserId); return Ok(Metric);
        }

        [HttpGet("GetMetric")]
        public async Task<IActionResult> GetMetric()
        {
            var Metric = await _MetricService.GetAllMetrics(); return Ok(Metric);
        }
    }
}
