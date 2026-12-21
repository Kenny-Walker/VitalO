using Microsoft.EntityFrameworkCore;
using VitalO.Context;

namespace VitalO.MachineLearning
{
    public sealed class VitalOMlTrainingRunner(VitalOContext dbContext, VitalOMlTrainer trainer)
    {
        public async Task<MlTrainingResult> TrainFromShardsAndFeedbackAsync(
            string corpusDirectory,
            string outputZipPath,
            long maxSyntheticRows = 450_000,
            CancellationToken cancellationToken = default)
        {
            var shardPaths = Directory.Exists(corpusDirectory)
                ? Directory.GetFiles(corpusDirectory, "vitalo-samples-*.jsonl")
                : [];

            var samples = new List<VitalOClassificationInput>(capacity: (int)Math.Min(maxSyntheticRows + 10_000, 1_000_000));

            await foreach (var row in VitalOSampleGenerator.ReadShardsAsync(shardPaths, maxSyntheticRows, cancellationToken))
            {
                samples.Add(row);
            }

            // 1. Approved domain rules/facts
            var knowledge = await dbContext.AIKnowledgeItems
                .AsNoTracking()
                .Where(k => k.IsApproved && !string.IsNullOrWhiteSpace(k.RuleOrFact))
                .ToListAsync(cancellationToken);

            foreach (var item in knowledge)
            {
                samples.Add(new VitalOClassificationInput
                {
                    Text = $"{item.Title} {item.RuleOrFact}".Trim(),
                    EntityType = item.Domain,
                    Amount = 0f,
                    Label = item.Domain
                });
            }

            // 2. Helpful or corrected AI interaction logs (scrub PII before production exports)
            var logs = await dbContext.AIInteractionLogs
                .AsNoTracking()
                .Where(l => (l.IsHelpful == true || !string.IsNullOrWhiteSpace(l.CorrectionText))
                            && !string.IsNullOrWhiteSpace(l.Intent))
                .ToListAsync(cancellationToken);

            foreach (var log in logs)
            {
                string text = !string.IsNullOrWhiteSpace(log.CorrectionText)
                    ? $"{log.UserPrompt} | {log.CorrectionText}"
                    : log.UserPrompt;

                if (string.IsNullOrWhiteSpace(text)) continue;

                samples.Add(new VitalOClassificationInput
                {
                    Text = text,
                    EntityType = "Chat",
                    Amount = 0f,
                    Label = log.Intent
                });
            }

            return trainer.TrainAndSave(samples, outputZipPath);
        }
    }
}