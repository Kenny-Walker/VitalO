using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateAIModelDto
    {
        public string ModelName { get; set; } = string.Empty;
        public string ModelVersion { get; set; } = "v1.0";
        public int? ParentModelId { get; set; }
        public List<int> ParentModelIds { get; set; } = [];
        public string Provider { get; set; } = "Hybrid";
        public AiCapabilities Capabilities { get; set; } = AiCapabilities.GenAiAssistant | AiCapabilities.MlNetClassifier;
        public string? SystemPrompt { get; set; }
        public string? ArtifactPath { get; set; }
        public decimal? MacroAccuracy { get; set; }
        public decimal? MicroAccuracy { get; set; }
        public bool SetAsActive { get; set; } = true;
        public bool CanExecuteTasks { get; set; } = true;
    }

    public class GetAIModelDto
    {
        public int ModelId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string ModelVersion { get; set; } = string.Empty;
        public int? ParentModelId { get; set; }
        public List<int> ParentModelIds { get; set; } = [];
        public string Provider { get; set; } = string.Empty;
        public AiCapabilities Capabilities { get; set; }
        public bool SupportsGenAi { get; set; }
        public bool SupportsMlNet { get; set; }
        public string? SystemPrompt { get; set; }
        public string? ArtifactPath { get; set; }
        public decimal? MacroAccuracy { get; set; }
        public decimal? MicroAccuracy { get; set; }
        public bool IsActive { get; set; }
        public bool CanExecuteTasks { get; set; }
    }

    public class AIModelResponse : BaseResponse
    {
        public List<GetAIModelDto> Data { get; set; } = new List<GetAIModelDto>();
    }

    public class LoneAIModelResponse : BaseResponse
    {
        public GetAIModelDto Data { get; set; } = new GetAIModelDto();
    }
}