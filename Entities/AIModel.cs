using VitalO.Contracts;

namespace VitalO.Entities
{
    public class AIModel : AuditableEntity
    {
        public string ModelName { get; set; }
        public string ModelVersion { get; set; }
        
    }
}
