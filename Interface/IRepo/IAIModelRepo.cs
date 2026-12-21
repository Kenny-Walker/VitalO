using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IAIModelRepo : IGenericRepo<AIModel>
    {
        Task<IList<AIModel>> GetAIModels();
        Task<AIModel> GetAIModel(int Id);
        Task<AIModel?> GetActiveAIModel(AiCapabilities? requiredCapability = null);
    }
}