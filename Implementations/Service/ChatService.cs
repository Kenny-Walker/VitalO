using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.MachineLearning;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class ChatService : IChatService
    {
        private readonly IChatRepo _chatRepo;
        private readonly IAIModelRepo _modelRepo;
        private readonly IMessageService _messageService;
        private readonly VitalOContext _context;
        private readonly VitalOMlPredictor _mlPredictor;

        public ChatService(
            IChatRepo chatRepo,
            IAIModelRepo modelRepo,
            IMessageService messageService,
            VitalOContext context,
            VitalOMlPredictor mlPredictor)
        {
            _chatRepo = chatRepo;
            _modelRepo = modelRepo;
            _messageService = messageService;
            _context = context;
            _mlPredictor = mlPredictor;
        }

        public async Task<ChatResponse> GetChatsByUserId(int UserId)
        {
            var chats = await _chatRepo.GetChatsByUserId(UserId);
            if (chats == null || chats.Count == 0)
            {
                return new ChatResponse
                {
                    Data = new List<GetChatDto>(),
                    Message = "Customer does not have any chats",
                    Success = false
                };
            }

            var chatList = chats.Select(GetChatDetails).ToList();
            return new ChatResponse
            {
                Data = chatList,
                Success = true,
                Message = "Chats Retrieved"
            };
        }

        public async Task<ChatAiTurnResponse> StartChatWithMessageAsync(CreateChatDto request)
        {
            var createMsg = request.CreateMessage ?? new CreateMessageDto();
            createMsg.ChatId = 0;
            createMsg.ModelId = request.ModelId > 0 ? request.ModelId : createMsg.ModelId;
            createMsg.UserId = request.UserId;

            var (createResponse, userMessage, chatId) = await _messageService.CreateMessageWithResultAsync(createMsg);
            if (!createResponse.Success || userMessage == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = createResponse.Message };
            }

            var model = await ResolveModelAsync(userMessage.ModelId > 0 ? userMessage.ModelId : null);
            if (model == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = "No active or matching AI model found." };
            }

            return await CompleteTurnAsync(chatId, model, userMessage, userMessage.IsScheduled, "General", null);
        }

        public async Task<ChatAiTurnResponse> SendMessageAsync(SendMessagePromptDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Info))
            {
                return new ChatAiTurnResponse { Success = false, Message = "Message Info (prompt) is required." };
            }

            int targetChatId = request.ChatId ?? 0;
            if (targetChatId == 0 && request.ModelId.HasValue && request.ModelId.Value > 0)
            {
                var latest = await _chatRepo.GetLatestChatByUserAndModelAsync(request.UserId, request.ModelId.Value);
                if (latest != null) targetChatId = latest.Id;
            }

            var createMsg = new CreateMessageDto
            {
                ChatId = targetChatId,
                ModelId = request.ModelId ?? 0,
                UserId = request.UserId,
                File = request.File,
                Info = request.Info.Trim(),
                IsScheduled = request.IsScheduled,
                ScheduledTime = request.ScheduledTime
            };

            var (createResponse, userMessage, chatId) = await _messageService.CreateMessageWithResultAsync(createMsg);
            if (!createResponse.Success || userMessage == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = createResponse.Message };
            }

            var model = await ResolveModelAsync(userMessage.ModelId > 0 ? userMessage.ModelId : null);
            if (model == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = "No active or matching AI model found." };
            }

            return await CompleteTurnAsync(
                chatId,
                model,
                userMessage,
                userMessage.IsScheduled,
                request.EntityTypeHint,
                request.AmountHint);
        }

        public async Task<ChatAiTurnResponse> ProcessScheduledMessageAsync(int messageId)
        {
            var userMessage = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == messageId && m.IsDeleted == false);

            if (userMessage == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = $"Scheduled message {messageId} not found." };
            }

            var model = await ResolveModelAsync(userMessage.ModelId > 0 ? userMessage.ModelId : null);
            if (model == null)
            {
                return new ChatAiTurnResponse { Success = false, Message = "No active AI model available." };
            }

            userMessage.IsScheduled = false;
            userMessage.ModelId = model.Id;
            await _context.SaveChangesAsync();

            return await CompleteTurnAsync(
                userMessage.ChatId,
                model,
                userMessage,
                isDeferred: false,
                entityTypeHint: "Scheduled",
                amountHint: null);
        }

        public async Task<BaseResponse> ConfirmTaskAsync(int interactionLogId, int userId, string actionKey)
        {
            var log = await _context.AIInteractionLogs
                .FirstOrDefaultAsync(x => x.Id == interactionLogId && x.IsDeleted == false);

            if (log == null)
            {
                return new BaseResponse { Success = false, Message = "Interaction log not found." };
            }

            log.Intent = $"ConfirmedTask:{actionKey}";
            await _context.SaveChangesAsync();

            if (log.ChatId.HasValue)
            {
                _context.Messages.Add(new Message
                {
                    ChatId = log.ChatId.Value,
                    ModelId = log.ModelId,
                    UserId = userId,
                    Info = $"Confirmed and executed action ({actionKey}).",
                    File = string.Empty,
                    Time = DateTime.UtcNow,
                    ScheduledTime = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return new BaseResponse { Success = true, Message = $"Task '{actionKey}' confirmed and executed." };
        }

        private async Task<ChatAiTurnResponse> CompleteTurnAsync(
            int chatId,
            AIModel model,
            Message userMessage,
            bool isDeferred,
            string entityTypeHint,
            decimal? amountHint)
        {
            var hydratedChat = await _chatRepo.GetChatById(chatId);

            if (isDeferred)
            {
                return new ChatAiTurnResponse
                {
                    Success = true,
                    Message = "Message scheduled for later processing.",
                    Chat = hydratedChat != null ? GetChatDetails(hydratedChat) : null,
                    IsDeferred = true
                };
            }

            string promptText = userMessage.Info ?? string.Empty;
            var mlInput = new VitalOClassificationInput
            {
                Text = promptText,
                EntityType = entityTypeHint,
                Amount = (float)(amountHint ?? 0m)
            };

            string? predictedLabel = await ResolveMlPredictionAsync(model, mlInput);

            int knowledgeCount = await _context.AIKnowledgeItems
                .CountAsync(k => k.IsApproved && k.IsDeleted == false);

            bool looksLikeTask = model.CanExecuteTasks && IsTaskRequest(promptText);

            PendingTaskActionDto? proposedTask = looksLikeTask
                ? new PendingTaskActionDto
                {
                    ActionKey = $"TASK_{predictedLabel ?? "GENERAL"}_{userMessage.Id}",
                    Summary = $"Proposed task from prompt: \"{Truncate(promptText, 120)}\". Please confirm before execution.",
                    RequiresConfirmation = true
                }
                : null;

            string replyText = BuildReplyText(model, promptText, predictedLabel, knowledgeCount, proposedTask);

            var assistantMessage = new Message
            {
                ChatId = chatId,
                ModelId = model.Id,
                UserId = userMessage.UserId,
                Info = replyText,
                File = string.Empty,
                Time = DateTime.UtcNow,
                IsScheduled = false,
                ScheduledTime = DateTime.UtcNow
            };

            _context.Messages.Add(assistantMessage);

            var log = new AIInteractionLog
            {
                ModelId = model.Id,
                ChatId = chatId,
                UserId = userMessage.UserId,
                Intent = proposedTask is not null ? "Task" : (predictedLabel ?? "Query"),
                UserPrompt = promptText,
                AssistantResponse = replyText
            };

            _context.AIInteractionLogs.Add(log);
            await _context.SaveChangesAsync();

            hydratedChat = await _chatRepo.GetChatById(chatId);

            return new ChatAiTurnResponse
            {
                Success = true,
                Message = "Response generated.",
                Chat = hydratedChat != null ? GetChatDetails(hydratedChat) : null,
                InteractionLogId = log.Id,
                IsDeferred = false,
                PredictedMlLabel = predictedLabel,
                ProposedTask = proposedTask
            };
        }

        private async Task<string?> ResolveMlPredictionAsync(AIModel model, VitalOClassificationInput mlInput)
        {
            if (!model.SupportsMlNet)
            {
                return null;
            }

            var lineages = await _context.AIModelLineages
                .AsNoTracking()
                .Include(l => l.ParentModel)
                .Where(l => l.ChildModelId == model.Id
                         && l.IsDeleted == false
                         && l.ParentModel != null
                         && l.ParentModel.IsDeleted == false
                         && !string.IsNullOrWhiteSpace(l.ParentModel.ArtifactPath))
                .ToListAsync();

            var weightedModels = new List<(string ZipPath, decimal Weight)>();

            foreach (var lineage in lineages)
            {
                var artifactPath = lineage.ParentModel!.ArtifactPath!;
                if (File.Exists(artifactPath))
                {
                    weightedModels.Add((artifactPath, lineage.Weight));
                }
            }

            if (!string.IsNullOrWhiteSpace(model.ArtifactPath) && File.Exists(model.ArtifactPath))
            {
                decimal childWeight = weightedModels.Count > 0 ? 1.0m : 1.0m;
                weightedModels.Add((model.ArtifactPath, childWeight));
            }

            if (weightedModels.Count > 1)
            {
                return _mlPredictor.PredictWeightedEnsemble(weightedModels, mlInput);
            }

            if (weightedModels.Count == 1)
            {
                return _mlPredictor.Predict(weightedModels[0].ZipPath, mlInput).PredictedLabel;
            }

            return null;
        }

        private async Task<AIModel?> ResolveModelAsync(int? modelId)
        {
            return modelId.HasValue
                ? await _modelRepo.GetAIModel(modelId.Value)
                : await _modelRepo.GetActiveAIModel();
        }

        public GetChatDto GetChatDetails(Chat x)
        {
            var parentIds = (x.AIModel?.ParentLineages ?? [])
                .Where(l => l.IsDeleted == false)
                .Select(l => l.ParentModelId)
                .Distinct()
                .ToList();

            if (x.AIModel?.ParentModelId is int primaryParentId && !parentIds.Contains(primaryParentId))
            {
                parentIds.Insert(0, primaryParentId);
            }

            return new GetChatDto
            {
                Id = x.Id,
                ModelId = x.ModelId,
                AIModel = x.AIModel == null
                    ? new GetAIModelDto { ModelId = x.ModelId }
                    : new GetAIModelDto
                    {
                        ModelId = x.AIModel.Id,
                        ModelName = x.AIModel.ModelName,
                        ModelVersion = x.AIModel.ModelVersion,
                        ParentModelId = x.AIModel.ParentModelId,
                        ParentModelIds = parentIds,
                        Provider = x.AIModel.Provider,
                        Capabilities = x.AIModel.Capabilities,
                        SupportsGenAi = x.AIModel.SupportsGenAi,
                        SupportsMlNet = x.AIModel.SupportsMlNet,
                        SystemPrompt = x.AIModel.SystemPrompt,
                        ArtifactPath = x.AIModel.ArtifactPath,
                        MacroAccuracy = x.AIModel.MacroAccuracy,
                        MicroAccuracy = x.AIModel.MicroAccuracy,
                        IsActive = x.AIModel.IsActive,
                        CanExecuteTasks = x.AIModel.CanExecuteTasks
                    },
                UserId = x.UserId,
                User = x.User == null
                    ? new GetUserDto { Id = x.UserId }
                    : new GetUserDto
                    {
                        Id = x.User.Id,
                        FirstName = x.User.FirstName,
                        LastName = x.User.LastName,
                        PhoneNumber = x.User.PhoneNumber,
                        Picture = x.User.Picture,
                        Email = x.User.Email
                    },
                Messages = (x.Messages ?? new List<Message>())
                    .Where(m => m.IsDeleted == false)
                    .OrderBy(m => m.Time)
                    .Select(c => new GetMessageDto
                    {
                        Id = c.Id,
                        ChatId = c.ChatId,
                        ModelId = c.ModelId,
                        UserId = c.UserId,
                        File = c.File,
                        Info = c.Info,
                        Time = c.Time,
                        IsScheduled = c.IsScheduled,
                        ScheduledTime = c.ScheduledTime
                    })
                    .ToList()
            };
        }

        private static bool IsTaskRequest(string prompt)
        {
            var lowered = prompt.ToLowerInvariant();
            return lowered.StartsWith("create ")
                || lowered.StartsWith("update ")
                || lowered.StartsWith("compare ")
                || lowered.Contains("generate ")
                || lowered.Contains("schedule ");
        }

        private static string BuildReplyText(
            AIModel model,
            string prompt,
            string? predictedLabel,
            int knowledgeCount,
            PendingTaskActionDto? proposedTask)
        {
            var lines = new List<string>
            {
                $"[{model.ModelName} {model.ModelVersion} | Rules: {knowledgeCount}]"
            };

            if (!string.IsNullOrWhiteSpace(predictedLabel))
            {
                lines.Add($"ML.NET Classification: {predictedLabel}");
            }

            lines.Add($"Reply to prompt: {Truncate(prompt, 200)}");

            if (proposedTask is not null)
            {
                lines.Add($"Action pending your confirmation ({proposedTask.ActionKey}).");
            }

            return string.Join(Environment.NewLine, lines);
        }

        private static string Truncate(string value, int maxLength)
            => value.Length <= maxLength ? value : value[..maxLength] + "...";
    }
}