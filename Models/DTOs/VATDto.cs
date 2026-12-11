namespace VitalO.Models.DTOs
{
    public class CreateVATDto
    {
        public double Rate { get; set; }
    }
    public class GetVATDto
    {
        public int Id { get; set; }
        public double Rate { get; set; }
    }
    public class VATResponse : BaseResponse
    {
        public List<GetVATDto> Data { get; set; } = new List<GetVATDto>();
    }
}
