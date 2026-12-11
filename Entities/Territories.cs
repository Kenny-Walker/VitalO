using VitalO.Contracts;
using VitalO.Entities.Workers;

namespace VitalO.Entities
{
    public class State : AuditableEntity
    {
        public string StateName { get; set; }
        public int? DirectorId { get; set; }
        public Employee Director { get; set; }
        public List<Region> Regions { get; set; }
    }
    public class Region : AuditableEntity
    {
        public int StateId { get; set; }
        public int? AdministratorId { get; set; }
        public Employee Administrator { get; set; }
        public string RegionName { get; set; }
        public List<Store> Stores { get; set; }

    }
}
