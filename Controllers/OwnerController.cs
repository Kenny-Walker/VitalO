using Hangfire;
using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Jobs;
using VitalO.MachineLearning;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Owner]")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        IOwnerService _OwnerService;
        private readonly IBackgroundJobClient _backgroundJobs;
        public OwnerController(IOwnerService OwnerService, IBackgroundJobClient backgroundJobs)
        {
            _OwnerService = OwnerService;
            _backgroundJobs = backgroundJobs;
        }

        [HttpPost("AddOwner")]
        public async Task<IActionResult> AddOwner([FromBody] CreateOwnerDto createOwner)
        {
            var Owner = await _OwnerService.CreateOwner(createOwner); return Ok(Owner);
        }

        [HttpPost("UpdateOwner")]
        public async Task<IActionResult> UpdateOwner([FromBody] UpdateOwnerDto updateOwner)
        {
            var Owner = await _OwnerService.UpdateOwner(updateOwner); return Ok(Owner);
        }

        [HttpGet("GetOwner")]
        public async Task<IActionResult> GetOwner(int UserId)
        {
            var Owner = await _OwnerService.GetOwnerByUserId(UserId); return Ok(Owner);
        }

        [HttpGet("GetOwners")]
        public async Task<IActionResult> GetOwners()
        {
            var Owner = await _OwnerService.GetAllOwners(); return Ok(Owner);
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdateOwnerPasswordDto updateOwner)
        {
            var Owner = await _OwnerService.UpdatePassword(updateOwner); return Ok(Owner);
        }

        [HttpDelete("DeleteProfile")]
        public async Task<IActionResult> DeleteProfile(int OwnerId)
        {
            var Owner = await _OwnerService.DeleteOwner(OwnerId); return Ok(Owner);
        }

        [Route("api/owner/ml")]
        [HttpPost("corpus/generate-10m")]
        public IActionResult EnqueueCorpusGeneration()
        {
            string corpusJobId = _backgroundJobs.Enqueue<MlCorpusJob>(
                job => job.Generate10MAsync(CancellationToken.None));

            // Chained Step 4: runs only after Generate10MAsync finishes successfully
            string trainJobId = _backgroundJobs.ContinueJobWith<MlTrainingJob>(
                corpusJobId,
                job => job.TrainVersionAsync(
                    "VitalO-Hybrid",
                    "v1.0",
                    "/var/lib/vitalo/ml-corpus-10m",
                    "/var/lib/vitalo/models/vitalo-v1.zip",
                    450_000,
                    CancellationToken.None));

            return Accepted(new { corpusJobId, trainJobId, status = "Enqueued" });
        }

        [HttpPost("train")]
        public IActionResult EnqueueTrainingOnly(
            [FromQuery] string modelName = "VitalO-Hybrid",
            [FromQuery] string versionLabel = "v1.1",
            [FromQuery] long maxSyntheticRows = 450_000)
        {
            string trainJobId = _backgroundJobs.Enqueue<MlTrainingJob>(
                job => job.TrainVersionAsync(
                    modelName,
                    versionLabel,
                    "/var/lib/vitalo/ml-corpus-10m",
                    $"/var/lib/vitalo/models/{versionLabel}.zip",
                    maxSyntheticRows,
                    CancellationToken.None));

            return Accepted(new { trainJobId, status = "Enqueued" });
        }
    }
}
