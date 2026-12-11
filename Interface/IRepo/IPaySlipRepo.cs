using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface IPaySlipRepo : IGenericRepo<PaySlip>
    {
        Task<IList<PaySlip>> GetPaySlips();
        Task<IList<PaySlip>> GetEmployeePaySlip(int EmployeeId);
    }
}
