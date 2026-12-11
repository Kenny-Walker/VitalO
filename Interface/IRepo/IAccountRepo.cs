using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IAccountRepo : IGenericRepo<Account>
    {
        Task<IList<Account>> GetAccounts();
        Task<Account> GetAccount(int Id);
    }
    public interface IEmployeeAccountRepo : IGenericRepo<EmployeeAccount>
    {
        Task<IList<EmployeeAccount>> GetAccounts();
        Task<EmployeeAccount> GetAccount(int EmployeeId);
    }
}
