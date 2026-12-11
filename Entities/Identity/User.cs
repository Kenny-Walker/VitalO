using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Workers;
namespace VitalO.Entities.Identity
{
    public class User : AuditableEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Picture { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public Employee Employee { get; set; }
        public Customer Customer { get; set; }
        public UserType UserType { get; set; }
        public string? PassCode { get; set; }
    }
}
