namespace VitalO.Models.DTOs
{
    public class CreateAIModelDto
    {
        public string ModelName { get; set; }
        public string ModelVersion { get; set; }
    }

    public class GetAIModelDto
    {
        public int ModelId { get; set; }
        public string ModelName { get; set; }
        public string ModelVersion { get; set; }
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
