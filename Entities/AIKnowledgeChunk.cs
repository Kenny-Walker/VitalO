using System.ComponentModel.DataAnnotations;
using VitalO.Contracts;

namespace VitalO.Entities
{
    public class AIKnowledgeChunk : AuditableEntity
    {
        public int KnowledgeItemId { get; set; }
        public AIKnowledgeItem KnowledgeItem { get; set; } = null!;

        [MaxLength(60)]
        public string Domain { get; set; } = "General";

        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;

        // Optional: populate when you wire an embedding generator (e.g., serialized float[] or pgvector)
        public string? EmbeddingJson { get; set; }

        public DateTime SourceUpdatedAt { get; set; } = DateTime.UtcNow;
    }
}