using VitalO.Entities;
using VitalO.Entities.Enums;

namespace VitalO.Interface.IRepo
{
    public interface ICustomerRepo : IGenericRepo<Customer>
    {
        Task<Customer> GetCustomer(int CustomerId);
        Task<Customer> GetCustomerByUserId(int UserId);
        Task<IList<Customer>> GetAllCustomers();
    }
}
