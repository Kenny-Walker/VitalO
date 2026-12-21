using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VitalO.Context;
using VitalO.Entities;

namespace VitalO.Jobs
{
    public sealed class KnowledgeIndexingJob(
        VitalOContext context,
        ILogger<KnowledgeIndexingJob> logger)
    {
        private const int ChunkSize = 600;
        private const int Overlap = 80;

        [AutomaticRetry(Attempts = 2)]
        public async Task RebuildIndexAsync(CancellationToken ct = default)
        {
            var approvedItems = await context.AIKnowledgeItems
                .Where(k => k.IsApproved && k.IsDeleted == false)
                .ToListAsync(ct);

            var approvedIds = approvedItems.Select(k => k.Id).ToHashSet();

            var existingChunks = await context.AIKnowledgeChunks.ToListAsync(ct);
            var staleChunks = existingChunks.Where(c => !approvedIds.Contains(c.KnowledgeItemId)).ToList();
            if (staleChunks.Count > 0)
                context.AIKnowledgeChunks.RemoveRange(staleChunks);

            var chunksByItem = existingChunks
                .Where(c => approvedIds.Contains(c.KnowledgeItemId))
                .GroupBy(c => c.KnowledgeItemId)
                .ToDictionary(g => g.Key, g => g.ToList());

            int indexedCount = 0;

            foreach (var item in approvedItems)
            {
                string sourceText = $"{item.Title}: {item.RuleOrFact}".Trim();
                var pieces = SplitText(sourceText, ChunkSize, Overlap);

                if (chunksByItem.TryGetValue(item.Id, out var current))
                    context.AIKnowledgeChunks.RemoveRange(current);

                for (int i = 0; i < pieces.Count; i++)
                {
                    context.AIKnowledgeChunks.Add(new AIKnowledgeChunk
                    {
                        KnowledgeItemId = item.Id,
                        Domain = string.IsNullOrWhiteSpace(item.Domain) ? "General" : item.Domain,
                        ChunkIndex = i,
                        Content = pieces[i],
                        SourceUpdatedAt = DateTime.UtcNow
                    });
                    indexedCount++;
                }
            }

            await context.SaveChangesAsync(ct);
            logger.LogInformation("Rebuilt RAG knowledge index: {ChunkCount} chunks from {ItemCount} items.",
                indexedCount, approvedItems.Count);
        }

        private static List<string> SplitText(string text, int size, int overlap)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            int step = Math.Max(1, size - overlap);
            for (int i = 0; i < text.Length; i += step)
            {
                int len = Math.Min(size, text.Length - i);
                result.Add(text.Substring(i, len));
                if (i + len >= text.Length) break;
            }
            return result;
        }
    }
}