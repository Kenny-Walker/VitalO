using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ITerritoriesService
    {
        Task<BaseResponse> CreateState(CreateStateDto createState);
        Task<BaseResponse> UpdateState(UpdateStateDto updateState);
        Task<BaseResponse> AssignDirector(AssignDirectorDto assignDirector);
        Task<StateResponse> GetStates();
        Task<BaseResponse> CreateRegion(CreateRegionDto createRegion);
        Task<BaseResponse> UpdateRegion(UpdateRegionDto updateRegion);
        Task<BaseResponse> AssignAdministrator(AssignAdministratorDto assignAdministrator);
        Task<RegionResponse> GetRegions();
    }
}
