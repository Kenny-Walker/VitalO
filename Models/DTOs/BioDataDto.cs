using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class AddBioData
    {
        public int UserId { get; set; }
        public int Systolic { get; set; }
        public int Diastolic { get; set; }
        public float OxygenSaturation { get; set; }
        public int HeartRate { get; set; }
    }
    
    public class GetBioDataDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public int Systolic { get; set; }
        public int Diastolic { get; set; }
        public float OxygenSaturation { get; set; }
        public int HeartRate { get; set; }
        public DateTime Date { get; set; }
    }
    public class BioDataResponse : BaseResponse
    {
        public List<GetBioDataDto> Data { get; set; } = new List<GetBioDataDto>();
    }
}
