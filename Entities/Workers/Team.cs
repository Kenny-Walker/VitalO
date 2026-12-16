using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Finance;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Team : AuditableEntity
    {
        public string TeamName { get; set; }
        public TeamType teamType { get; set; }
        public List<WorkerTeamChat> Chats { get; set; }
        public List<EmployeeTeam> Employees { get; set; }
        public List<Meeting> Meeting { get; set; }
        public List<Announcement> Announcement { get; set; }
    }
}
