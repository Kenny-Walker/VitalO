using VitalO.Contracts;
using System.Text.Json.Serialization;
using VitalO.Entities.Workers;

namespace VitalO.Entities
{
    public class Account : AuditableEntity
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public string BusinessName { get; set; } = "";
        public string BankName { get; set; } = "";
        public string AccountNumber { get; set; } = ""; // 10-digit NUBAN
        public string QRCode { get; set; }

    }
    public class EmployeeAccount : AuditableEntity
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public string? AccountName { get; set; } = "";
        public string? BankName { get; set; } = "";
        public string? AccountNumber { get; set; } = ""; // 10-digit NUBAN

    }
}
