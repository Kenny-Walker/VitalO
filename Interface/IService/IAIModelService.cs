using VitalO.Entities;
using VitalO.Models.DTOs;
namespace VitalO.Interface.IService
{
    public interface IAIModelService
    {
        Task<BaseResponse> AddAIModel(CreateAIModelDto createAIModel);
        Task<AIModelResponse> GetAllAIModels();
        Task<BaseResponse> GetAIModel(int Id);
        Task<BaseResponse> DeprecateAIModel(int Id);
    }
}
