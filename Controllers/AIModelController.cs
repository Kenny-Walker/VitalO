using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[AIModel]")]
    [ApiController]
    public class AIModelController : ControllerBase
    {
        IAIModelService _aiModelService;
        public AIModelController(IAIModelService aiModelService)
        {
            _aiModelService = aiModelService;
        }
        [HttpPost("AddModel")]
        public async Task<IActionResult> AddModel([FromForm] CreateAIModelDto createModel)
        {
            var aiModel = await _aiModelService.AddAIModel(createModel); return Ok(aiModel);
        }

        [HttpDelete("DeprecateModel")]
        public async Task<IActionResult> DeprecateModel(int ModelId)
        {
            var aiModel = await _aiModelService.DeprecateAIModel(ModelId); return Ok(aiModel);
        }

        [HttpGet("GetModel")]
        public async Task<IActionResult> GetModel(int ModelId)
        {
            var aiModel = await _aiModelService.GetAIModel(ModelId); return Ok(aiModel);
        }

        [HttpGet("GetModels")]
        public async Task<IActionResult> GetModels()
        {
            var aiModel = await _aiModelService.GetAllAIModels(); return Ok(aiModel);
        }
    }
}
