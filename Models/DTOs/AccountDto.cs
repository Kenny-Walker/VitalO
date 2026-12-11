using System.Text.Json.Serialization;
using VitalO.Contracts;
using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateAccountDto
    {
        public int StoreId { get; set; }
        public string BusinessName { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }

    }
    public class UpdateEmployeeAccountDto
    {
        public int EmployeeId { get; set; }
        public string? AccountName { get; set; } = "";
        public string? BankName { get; set; } = "";
        public string? AccountNumber { get; set; } = ""; // 10-digit NUBAN

    }
    public class GetEmployeeAccountDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? AccountName { get; set; } = "";
        public string? BankName { get; set; } = "";
        public string? AccountNumber { get; set; } = ""; // 10-digit NUBAN

    }
    public class UpdateAccountDto
    {
        public int Id { get; set; }
        public string BusinessName { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }

    }
    public class GetAccountDto
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public string BusinessName { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
    }
    public class AccountResponse : BaseResponse
    {
        public List<GetAccountDto> Data { get; set; } = new List<GetAccountDto>();
    }
    public class EmployeeAccountResponse : BaseResponse
    {
        public List<GetEmployeeAccountDto> Data { get; set; } = new List<GetEmployeeAccountDto>();
    }
    public class LoneEmployeeAccountResponse : BaseResponse
    {
        public GetEmployeeAccountDto Data { get; set; } = new GetEmployeeAccountDto();
    }

}
