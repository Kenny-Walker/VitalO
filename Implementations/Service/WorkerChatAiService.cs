using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Workers;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.MachineLearning;

namespace VitalO.Implementations.Service
{
    public interface IWorkerChatAiService
    {
        Task<WorkerMessage> PromptInWorkerChatAsync(int workerChatId, int senderId, string prompt, int? modelId = null, CancellationToken ct = default);
        Task<WorkerTeamMessage> PromptInWorkerTeamChatAsync(int workerTeamChatId, int senderId, string prompt, int? modelId = null, CancellationToken ct = default);
    }

    public sealed class WorkerChatAiService(
        VitalOContext context,
        IAIModelRepo modelRepo,
        VitalOMlPredictor mlPredictor,
        IKnowledgeRetrieverService knowledgeRetriever) : IWorkerChatAiService
    {
        public async Task<WorkerMessage> PromptInWorkerChatAsync(
            int workerChatId,
            int senderId,
            string prompt,
            int? modelId = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt text is required.", nameof(prompt));

            AIModel model = (modelId.HasValue
                ? await modelRepo.GetAIModel(modelId.Value)
                : await modelRepo.GetActiveAIModel())
                ?? throw new InvalidOperationException("No active AIModel found.");

            var now = DateTime.UtcNow;
            var userMsg = new WorkerMessage
            {
                WorkerChatId = workerChatId,
                ModelId = model.Id,
                SenderId = senderId,
                Info = prompt.Trim(),
                File = string.Empty,
                Time = now,
                IsScheduled = false
            };

            context.WorkerMessages.Add(userMsg);
            await context.SaveChangesAsync(ct);

            var (replyText, predictedLabel) = await GenerateReplyAsync(model, userMsg.Info!, ct);

            var aiMsg = new WorkerMessage
            {
                WorkerChatId = workerChatId,
                PreviousMessageId = userMsg.Id,
                ModelId = model.Id,
                SenderId = null, // null indicates AI assistant reply
                ReceiverId = senderId,
                Info = replyText,
                File = string.Empty,
                Time = DateTime.UtcNow,
                IsScheduled = false
            };

            context.WorkerMessages.Add(aiMsg);
            context.AIInteractionLogs.Add(new AIInteractionLog
            {
                ModelId = model.Id,
                UserId = senderId,
                Intent = predictedLabel ?? "WorkerQuery",
                UserPrompt = userMsg.Info!,
                AssistantResponse = replyText
            });

            await context.SaveChangesAsync(ct);
            return aiMsg;
        }

        public async Task<WorkerTeamMessage> PromptInWorkerTeamChatAsync(
            int workerTeamChatId,
            int senderId,
            string prompt,
            int? modelId = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt text is required.", nameof(prompt));

            AIModel model = (modelId.HasValue
                ? await modelRepo.GetAIModel(modelId.Value)
                : await modelRepo.GetActiveAIModel())
                ?? throw new InvalidOperationException("No active AIModel found.");

            var now = DateTime.UtcNow;
            var userMsg = new WorkerTeamMessage
            {
                WorkerChatId = workerTeamChatId,
                ModelId = model.Id,
                SenderId = senderId,
                ReceiverId = [],
                File = string.Empty,
                Info = prompt.Trim(),
                Time = now,
                IsScheduled = false,
                ScheduledTime = now
            };

            context.WorkerTeamMessages.Add(userMsg);
            await context.SaveChangesAsync(ct);

            var (replyText, predictedLabel) = await GenerateReplyAsync(model, userMsg.Info!, ct);

            var aiMsg = new WorkerTeamMessage
            {
                WorkerChatId = workerTeamChatId,
                PreviousMessageId = userMsg.Id,
                ModelId = model.Id,
                SenderId = null, // null indicates AI assistant reply
                ReceiverId = [senderId],
                File = string.Empty,
                Info = replyText,
                Time = DateTime.UtcNow,
                IsScheduled = false,
                ScheduledTime = DateTime.UtcNow
            };

            context.WorkerTeamMessages.Add(aiMsg);
            context.AIInteractionLogs.Add(new AIInteractionLog
            {
                ModelId = model.Id,
                UserId = senderId,
                Intent = predictedLabel ?? "WorkerTeamQuery",
                UserPrompt = userMsg.Info!,
                AssistantResponse = replyText
            });

            await context.SaveChangesAsync(ct);
            return aiMsg;
        }

        private async Task<(string Reply, string? PredictedLabel)> GenerateReplyAsync(
    AIModel model,
    string prompt,
    CancellationToken ct)
        {
            string? predictedLabel = null;
            if (model.SupportsMlNet && !string.IsNullOrWhiteSpace(model.ArtifactPath) && File.Exists(model.ArtifactPath))
            {
                var prediction = mlPredictor.Predict(model.ArtifactPath, new VitalOClassificationInput
                {
                    Text = prompt,
                    EntityType = "WorkerChat",
                    Amount = 0f
                });
                predictedLabel = prediction.PredictedLabel;
            }

            var snippets = await knowledgeRetriever.RetrieveAsync(prompt, predictedLabel, topK: 5, ct);
            string contextBlock = snippets.Count == 0
                ? "No matching knowledge snippets."
                : string.Join("\n", snippets.Select(s => $"- [{s.Domain}] {s.Title}: {s.Content}"));

            string reply = $"[{model.ModelName} {model.ModelVersion} | Snippets: {snippets.Count}]"
                         + (predictedLabel is not null ? $"\nClassification: {predictedLabel}" : string.Empty)
                         + $"\nContext:\n{contextBlock}"
                         + $"\nProcessed worker prompt: {prompt}";

            return (reply, predictedLabel);
        }
    }
}