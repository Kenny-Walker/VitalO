using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IBioDataService
    {
        Task<BaseResponse> AddBioData(AddBioData createBioData);
        Task<BioDataResponse> GetUserBioData(int userId);

    }
}
