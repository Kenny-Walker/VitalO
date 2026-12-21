using System.ComponentModel.DataAnnotations;
using VitalO.Contracts;

namespace VitalO.Entities
{
    public class AIKnowledgeItem : AuditableEntity
    {
        public string Domain { get; set; } = "General";
        public string Title { get; set; } = string.Empty;
        public string RuleOrFact { get; set; } = string.Empty;
        public string Source { get; set; } = "User";
        public bool IsApproved { get; set; } = true;
    }
}