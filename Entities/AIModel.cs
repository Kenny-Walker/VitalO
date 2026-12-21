using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VitalO.Contracts;

namespace VitalO.Entities
{
    [Flags]
    public enum AiCapabilities
    {
        None = 0,
        GenAiAssistant = 1 << 0,
        MlNetClassifier = 1 << 1
    }

    public class AIModel : AuditableEntity
    {
        [MaxLength(120)]
        public string ModelName { get; set; } = string.Empty;

        [MaxLength(40)]
        public string ModelVersion { get; set; } = "v1.0";

        public int? ParentModelId { get; set; }
        public AIModel? ParentModel { get; set; }

        [MaxLength(60)]
        public string Provider { get; set; } = "Hybrid";

        public AiCapabilities Capabilities { get; set; } = AiCapabilities.GenAiAssistant | AiCapabilities.MlNetClassifier;

        public string? SystemPrompt { get; set; }

        [MaxLength(500)]
        public string? ArtifactPath { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal? MacroAccuracy { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal? MicroAccuracy { get; set; }

        public bool IsActive { get; set; }
        public bool CanExecuteTasks { get; set; } = true;

        [NotMapped]
        public bool SupportsGenAi => Capabilities.HasFlag(AiCapabilities.GenAiAssistant);

        [NotMapped]
        public bool SupportsMlNet => Capabilities.HasFlag(AiCapabilities.MlNetClassifier);

        public ICollection<AIModelLineage> ParentLineages { get; set; } = [];
        public ICollection<AIModelLineage> ChildLineages { get; set; } = [];
        public ICollection<AIInteractionLog> Interactions { get; set; } = [];

    }
}