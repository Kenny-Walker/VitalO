using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities;

namespace VitalO.Data
{
    public static class AiKnowledgeSeeder
    {
        public static async Task SeedAsync(VitalOContext context, CancellationToken ct = default)
        {
            var rules = new List<AIKnowledgeItem>
            {
                // AI & ML lifecycle entities
                new()
                {
                    Domain = "AIModel",
                    Title = "AIModel Version & Artifact Rule",
                    RuleOrFact = "Only activate an AIModel version after verifying its ArtifactPath, evaluation metrics, and required capabilities.",
                    Source = "Owner",
                    IsApproved = true
                },
                new()
                {
                    Domain = "AIModelLineage",
                    Title = "AIModelLineage Inheritance Rule",
                    RuleOrFact = "Record parent-child model links and weights explicitly so child versions preserve inherited prompts and evaluation lineage.",
                    Source = "Owner",
                    IsApproved = true
                },
                new()
                {
                    Domain = "AIKnowledgeItem",
                    Title = "AIKnowledgeItem Approval Rule",
                    RuleOrFact = "Treat only IsApproved, non-deleted AIKnowledgeItem records as authoritative domain rules across model upgrades.",
                    Source = "Owner",
                    IsApproved = true
                },
                new()
                {
                    Domain = "AIKnowledgeChunk",
                    Title = "AIKnowledgeChunk Indexing Rule",
                    RuleOrFact = "Rebuild AIKnowledgeChunk rows asynchronously via Hangfire whenever source knowledge items change, and purge stale chunks.",
                    Source = "Owner",
                    IsApproved = true
                },
                new()
                {
                    Domain = "AIInteractionLog",
                    Title = "AIInteractionLog Audit & Feedback Rule",
                    RuleOrFact = "Log every prompt and reply with ModelId and Intent, scrub PII before exports, and require review before promoting corrections.",
                    Source = "Owner",
                    IsApproved = true
                },

                // Customer / general chat entities
                new()
                {
                    Domain = "Chat",
                    Title = "Chat Session Scoping Rule",
                    RuleOrFact = "Scope customer Chat threads to their owning User and AIModel, and verify ownership before reading or appending turns.",
                    Source = "User",
                    IsApproved = true
                },
                new()
                {
                    Domain = "Message",
                    Title = "Message Scheduling & Confirmation Rule",
                    RuleOrFact = "Respect IsScheduled and ScheduledTime on Message entries, and gate state-changing tasks behind explicit confirmation.",
                    Source = "User",
                    IsApproved = true
                },

                // Worker chat entities
                new()
                {
                    Domain = "TeamCommunication",
                    Title = "WorkerChat Direct Thread Rule",
                    RuleOrFact = "Keep direct WorkerChat guidance scoped to authorized participants and avoid leaking cross-team or customer PII.",
                    Source = "User",
                    IsApproved = true
                },
                new()
                {
                    Domain = "TeamCommunication",
                    Title = "WorkerTeamChat Channel Rule",
                    RuleOrFact = "Post team-wide operational updates and escalations in WorkerTeamChat with clear ownership and next steps.",
                    Source = "User",
                    IsApproved = true
                },
                new()
                {
                    Domain = "TeamMembership",
                    Title = "WorkerChatMembers Role Rule",
                    RuleOrFact = "Enforce Owner vs. member permissions from WorkerChatMembers before allowing roster changes or sensitive actions.",
                    Source = "User",
                    IsApproved = true
                },
                new()
                {
                    Domain = "TeamCommunication",
                    Title = "WorkerMessage Dispatch Rule",
                    RuleOrFact = "Preserve PreviousMessageId reply chains and validate attachments on WorkerMessage records before persistence.",
                    Source = "User",
                    IsApproved = true
                },
                new()
                {
                    Domain = "TeamCommunication",
                    Title = "WorkerTeamMessage Schedule Rule",
                    RuleOrFact = "Verify ScheduledTime and recipient lists on WorkerTeamMessage dispatches so deferred alerts do not fire early.",
                    Source = "User",
                    IsApproved = true
                }
            };

            var existingTitles = (await context.AIKnowledgeItems
                .AsNoTracking()
                .Select(k => k.Title)
                .ToListAsync(ct))
                .ToHashSet();
            var toAdd = rules.Where(r => !existingTitles.Contains(r.Title)).ToList();
            if (toAdd.Count == 0)
                return;

            context.AIKnowledgeItems.AddRange(toAdd);
            await context.SaveChangesAsync(ct);
        }
    }
}