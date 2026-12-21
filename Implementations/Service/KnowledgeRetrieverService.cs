using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Interface.IService;

namespace VitalO.Implementations.Service
{
    public sealed class KnowledgeRetrieverService(VitalOContext context) : IKnowledgeRetrieverService
    {
        public async Task<IReadOnlyList<RetrievedKnowledgeSnippet>> RetrieveAsync(
            string query,
            string? domainHint,
            int topK = 5,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(query) || topK <= 0)
                return [];

            string[] terms = query
                .ToLowerInvariant()
                .Split([' ', '\t', '\r', '\n', ',', '.', '?', '!', ':', ';'],
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(t => t.Length >= 3)
                .Distinct()
                .ToArray();

            var chunks = await context.AIKnowledgeChunks
                .AsNoTracking()
                .Include(c => c.KnowledgeItem)
                .Where(c => c.IsDeleted == false
                            && c.KnowledgeItem != null
                            && c.KnowledgeItem.IsApproved
                            && c.KnowledgeItem.IsDeleted == false)
                .ToListAsync(ct);

            // Fallback if indexing hasn't run yet
            if (chunks.Count == 0)
            {
                var items = await context.AIKnowledgeItems
                    .AsNoTracking()
                    .Where(k => k.IsApproved && k.IsDeleted == false)
                    .ToListAsync(ct);

                return ScoreItems(items, domainHint, terms, topK);
            }

            return chunks
                .Select(c =>
                {
                    string haystack = $"{c.KnowledgeItem.Title} {c.Content}".ToLowerInvariant();
                    double score = 0;

                    if (!string.IsNullOrWhiteSpace(domainHint)
                        && string.Equals(c.Domain, domainHint, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 2.0;
                    }

                    foreach (string term in terms)
                    {
                        if (haystack.Contains(term, StringComparison.Ordinal))
                            score += 1.0;
                    }

                    return new RetrievedKnowledgeSnippet(
                        c.KnowledgeItemId,
                        c.Domain,
                        c.KnowledgeItem.Title,
                        c.Content,
                        score);
                })
                .Where(s => s.Score > 0 || string.IsNullOrWhiteSpace(domainHint))
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.KnowledgeItemId)
                .Take(topK)
                .ToList();
        }

        private static IReadOnlyList<RetrievedKnowledgeSnippet> ScoreItems(
            IEnumerable<Entities.AIKnowledgeItem> items,
            string? domainHint,
            string[] terms,
            int topK)
        {
            return items
                .Select(k =>
                {
                    string haystack = $"{k.Title} {k.RuleOrFact}".ToLowerInvariant();
                    double score = 0;

                    if (!string.IsNullOrWhiteSpace(domainHint)
                        && string.Equals(k.Domain, domainHint, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 2.0;
                    }

                    foreach (string term in terms)
                    {
                        if (haystack.Contains(term, StringComparison.Ordinal))
                            score += 1.0;
                    }

                    return new RetrievedKnowledgeSnippet(k.Id, k.Domain, k.Title, k.RuleOrFact, score);
                })
                .OrderByDescending(s => s.Score)
                .Take(topK)
                .ToList();
        }
    }
}