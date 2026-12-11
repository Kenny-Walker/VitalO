using VitalO.Entities;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class CreateStateDto
    {
        public string StateName { get; set; }
    }
    public class UpdateStateDto
    {
        public int Id { get; set; }
        public string StateName { get; set; }
    }
    public class AssignDirectorDto
    {
        public int StateId { get; set; }
        public int DirectorId { get; set; }
    }
    public class GetStateDto
    {
        public int Id { get; set; }
        public string StateName { get; set; }
        public int? DirectorId { get; set; }
        public GetEmployeeDto Director { get; set; }
        public List<GetRegionDto> Regions { get; set; }
    }
    public class CreateRegionDto
    {
        public int StateId { get; set; }
        public string RegionName { get; set; }
    }
    public class UpdateRegionDto
    {
        public int Id { get; set; }
        public string RegionName { get; set; }
    }
    public class AssignAdministratorDto
    {
        public int RegionId { get; set; }
        public int AdministratorId { get; set; }
    }
    public class GetRegionDto 
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public int? AdministratorId { get; set; }
        public GetEmployeeDto Administrator { get; set; }
        public string RegionName { get; set; }
        public List<GetStoreDto> Stores { get; set; }
    }

    public class StateResponse : BaseResponse
    {
        public List<GetStateDto> Data { get; set; } = new List<GetStateDto>();
    }

    public class RegionResponse : BaseResponse
    {
        public List<GetRegionDto> Data { get; set; } = new List<GetRegionDto>();
    }
}
