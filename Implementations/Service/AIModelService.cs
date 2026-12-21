using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class AIModelService : IAIModelService
    {
        private readonly IAIModelRepo _modelRepo;
        private readonly INotificationRepo _notificationRepo;
        private readonly VitalOContext _context;

        public AIModelService(
            IAIModelRepo modelRepo,
            INotificationRepo notificationRepo,
            VitalOContext context)
        {
            _modelRepo = modelRepo;
            _notificationRepo = notificationRepo;
            _context = context;
        }

        public async Task<BaseResponse> AddAIModel(CreateAIModelDto createAIModel)
        {
            var capabilities = createAIModel.Capabilities == AiCapabilities.None
                ? AiCapabilities.GenAiAssistant | AiCapabilities.MlNetClassifier
                : createAIModel.Capabilities;

            var parentIds = new List<int>();
            if (createAIModel.ParentModelIds is { Count: > 0 })
            {
                parentIds.AddRange(createAIModel.ParentModelIds);
            }
            if (createAIModel.ParentModelId.HasValue)
            {
                parentIds.Add(createAIModel.ParentModelId.Value);
            }
            parentIds = parentIds.Distinct().ToList();

            var parents = new List<AIModel>();
            foreach (var parentId in parentIds)
            {
                var parent = await _modelRepo.GetAIModel(parentId);
                if (parent == null)
                {
                    return new BaseResponse
                    {
                        Message = $"Parent AI Model ({parentId}) not found",
                        Success = false
                    };
                }
                parents.Add(parent);
            }

            int? primaryParentId = createAIModel.ParentModelId ?? parents.FirstOrDefault()?.Id;

            if (parents.Count == 0 && createAIModel.SetAsActive)
            {
                var currentActive = await _modelRepo.GetActiveAIModel();
                if (currentActive != null)
                {
                    parents.Add(currentActive);
                    primaryParentId = currentActive.Id;
                }
            }

            string? mergedSystemPrompt = createAIModel.SystemPrompt;
            if (string.IsNullOrWhiteSpace(mergedSystemPrompt) && parents.Count > 0)
            {
                var prompts = parents
                    .Select(p => p.SystemPrompt)
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Distinct()
                    .ToList();

                if (prompts.Count > 0)
                {
                    mergedSystemPrompt = string.Join("\n\n---\n\n", prompts);
                }
            }

            string? resolvedArtifactPath = createAIModel.ArtifactPath;
            if (string.IsNullOrWhiteSpace(resolvedArtifactPath) && parents.Count > 0)
            {
                resolvedArtifactPath = parents
                    .Where(p => !string.IsNullOrWhiteSpace(p.ArtifactPath))
                    .OrderByDescending(p => p.MicroAccuracy ?? 0m)
                    .Select(p => p.ArtifactPath)
                    .FirstOrDefault();
            }

            if (createAIModel.SetAsActive)
            {
                var existingModels = await _modelRepo.GetAIModels();
                foreach (var existing in existingModels.Where(m => m.IsActive))
                {
                    existing.IsActive = false;
                    await _modelRepo.UpdateAsync(existing);
                }
            }

            var model = new AIModel
            {
                ModelName = createAIModel.ModelName,
                ModelVersion = createAIModel.ModelVersion,
                ParentModelId = primaryParentId,
                Provider = string.IsNullOrWhiteSpace(createAIModel.Provider) ? "Hybrid" : createAIModel.Provider,
                Capabilities = capabilities,
                SystemPrompt = mergedSystemPrompt,
                ArtifactPath = resolvedArtifactPath,
                MacroAccuracy = createAIModel.MacroAccuracy,
                MicroAccuracy = createAIModel.MicroAccuracy,
                IsActive = createAIModel.SetAsActive,
                CanExecuteTasks = createAIModel.CanExecuteTasks
            };

            await _modelRepo.CreateAsync(model);

            if (parents.Count > 0)
            {
                decimal weight = 1.0m / parents.Count;
                foreach (var parent in parents)
                {
                    _context.AIModelLineages.Add(new AIModelLineage
                    {
                        ChildModelId = model.Id,
                        ParentModelId = parent.Id,
                        Weight = Math.Round(weight, 4),
                        InheritSystemPrompt = !string.IsNullOrWhiteSpace(parent.SystemPrompt),
                        InheritArtifact = !string.IsNullOrWhiteSpace(resolvedArtifactPath)
                            && parent.ArtifactPath == resolvedArtifactPath
                    });
                }
                await _context.SaveChangesAsync();
            }

            var notification = new Notification
            {
                UserId = null,
                EntityId = model.Id,
                Entity = EntityType.AIModel,
                Details = $"AI Model Added: {model.ModelName} ({model.ModelVersion}) [{model.Capabilities}] Parents: {parents.Count}"
            };
            await _notificationRepo.CreateAsync(notification);

            return new BaseResponse
            {
                Message = "AI Model Added",
                Success = true
            };
        }

        public async Task<BaseResponse> DeprecateAIModel(int Id)
        {
            var model = await _modelRepo.GetAIModel(Id);
            if (model == null)
            {
                return new BaseResponse
                {
                    Message = "AI Model Missing",
                    Success = false
                };
            }

            model.IsActive = false;
            model.IsDeleted = true;
            await _modelRepo.DeleteAsync(model);

            var notification = new Notification
            {
                UserId = null,
                EntityId = model.Id,
                Entity = EntityType.AIModel,
                Details = $"{model.ModelName} {model.ModelVersion} Deprecated"
            };
            await _notificationRepo.CreateAsync(notification);

            return new BaseResponse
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
                return new LoneAIModelResponse
                {
                    Data = null,
                    Message = "AI Model Missing",
                    Success = false
                };
            }

            return new LoneAIModelResponse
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
                return new AIModelResponse
                {
                    Data = null,
                    Message = "Couldn't Retrieve AI Models",
                    Success = false
                };
            }

            var modelList = new List<GetAIModelDto>();
            foreach (var x in model)
            {
                modelList.Add(GetAIModelDetails(x));
            }

            return new AIModelResponse
            {
                Data = modelList,
                Success = true,
                Message = "AI Models Retrieved Successfully"
            };
        }

        public GetAIModelDto GetAIModelDetails(AIModel x)
        {
            var parentIds = (x.ParentLineages ?? [])
                .Select(l => l.ParentModelId)
                .Distinct()
                .ToList();

            if (x.ParentModelId.HasValue && !parentIds.Contains(x.ParentModelId.Value))
            {
                parentIds.Insert(0, x.ParentModelId.Value);
            }

            return new GetAIModelDto()
            {
                ModelId = x.Id,
                ModelName = x.ModelName,
                ModelVersion = x.ModelVersion,
                ParentModelId = x.ParentModelId,
                ParentModelIds = parentIds,
                Provider = x.Provider,
                Capabilities = x.Capabilities,
                SupportsGenAi = x.SupportsGenAi,
                SupportsMlNet = x.SupportsMlNet,
                SystemPrompt = x.SystemPrompt,
                ArtifactPath = x.ArtifactPath,
                MacroAccuracy = x.MacroAccuracy,
                MicroAccuracy = x.MicroAccuracy,
                IsActive = x.IsActive,
                CanExecuteTasks = x.CanExecuteTasks
            };
        }
    }
}