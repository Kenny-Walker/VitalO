namespace VitalO.Models.DTOs
{
    public class CreateWorkerMessageDto
    {
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public IFormFile? File { get; set; }
        public string? Info { get; set; }
    }
    public class UpdateWorkerMessageDto
    {
        public int Id { get; set; }
        public string Info { get; set; }
        public DateTime Time { get; set; }
    }
    public class GetWorkerMessageDto
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public int ModelId { get; set; }
        public int UserId { get; set; }
        public string? File { get; set; }
        public string? Info { get; set; }
        public DateTime Time { get; set; }
    }
    public class WorkerMessageResponse : BaseResponse
    {
        public List<GetWorkerMessageDto> Data { get; set; } = new List<GetWorkerMessageDto>();
    }
}
