using System.ComponentModel.DataAnnotations;
using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class AIInteractionLog : AuditableEntity
    {
        public int ModelId { get; set; }
        public AIModel AIModel { get; set; } = null!;
        public int? ChatId { get; set; }
        public Chat? Chat { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string Intent { get; set; } = "General";
        public string UserPrompt { get; set; } = string.Empty;
        public string AssistantResponse { get; set; } = string.Empty;
        public bool? IsHelpful { get; set; }
        public string? CorrectionText { get; set; }
        public int? PromotedKnowledgeItemId { get; set; }
        public AIKnowledgeItem? PromotedKnowledgeItem { get; set; }
    }
}
