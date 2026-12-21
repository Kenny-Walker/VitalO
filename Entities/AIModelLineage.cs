using VitalO.Contracts;

namespace VitalO.Entities
{
    public class AIModelLineage : AuditableEntity
    {
        public int ChildModelId { get; set; }
        public AIModel ChildModel { get; set; } = null!;

        public int ParentModelId { get; set; }
        public AIModel ParentModel { get; set; } = null!;

        public decimal Weight { get; set; } = 1.0m;
        public bool InheritSystemPrompt { get; set; } = true;
        public bool InheritArtifact { get; set; }
    }
}