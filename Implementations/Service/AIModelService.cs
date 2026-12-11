using System.Security.Principal;
using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class AIModelService : IAIModelService
    {
        IAIModelRepo _modelRepo;
        INotificationRepo _notificationRepo;
        public AIModelService(IAIModelRepo modelRepo, INotificationRepo notificationRepo)
        {
            _modelRepo = modelRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddAIModel(CreateAIModelDto createAIModel)
        {
            var model = new AIModel()
            {
                ModelName = createAIModel.ModelName,
                ModelVersion = createAIModel.ModelVersion
            };
            await _modelRepo.CreateAsync(model);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = model.Id,
                Entity = Entities.Enums.EntityType.AIModel,
                Details = "AI Model Added",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "AI Model Added",
                Success = true
            };
        }
        public async Task<BaseResponse> DeprecateAIModel(int Id)
        {
            var model = await _modelRepo.GetAIModel(Id);
            if(model == null)
            {
                return new BaseResponse()
                {
                    Message = "AI Model Missing",
                    Success = false
                };
            }
            model.IsDeleted = true;
            await _modelRepo.DeleteAsync(model);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = model.Id,
                Entity = Entities.Enums.EntityType.AIModel,
                Details = $"{model.ModelName} {model.ModelVersion} Deprecated",
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "AI Model Deprecated",
                Success = true
            };
        }

        public async Task<BaseResponse> GetAIModel(int Id)
        {
            var model = await _modelRepo.GetAIModel(Id);
            if (model == null)
            {
                return new LoneAIModelResponse()
                {
                    Data = null,
                    Message = "AI Model Missing",
                    Success = false
                };
            }
            return new LoneAIModelResponse()
            {
                Data = GetAIModelDetails(model),
                Message = "AI Model Retrieved",
                Success = true
            };
        }

        public async Task<AIModelResponse> GetAllAIModels()
        {
            var model = await _modelRepo.GetAIModels();
            if (model == null)
            {
                return new AIModelResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve AI Models",
                    Success = false
                };
            }
            var modelList = new List<GetAIModelDto>();
            foreach (var x in model) modelList.Add(GetAIModelDetails(x));
            return new AIModelResponse
            {
                Data = modelList,
                Success = true,
                Message = "AI Models Retrieved Successfully"
            };
        }
        public GetAIModelDto GetAIModelDetails(AIModel x)
        {
            return new GetAIModelDto()
            {
                ModelId = x.Id,
                ModelName = x.ModelName,
                ModelVersion = x.ModelVersion
            };
        }

    }
}
