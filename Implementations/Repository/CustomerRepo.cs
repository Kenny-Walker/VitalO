using VitalO.Context;
using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class CustomerRepo : GenericRepo<Customer>, ICustomerRepo
    {
        public CustomerRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Customer>> GetAllCustomers()
        {
            return await _Context.Customers.Include(Customers => Customers.User).Where(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<IList<Customer>> GetAllVerifiedCustomers(CustomerStatus Status)
        {
            return await _Context.Customers.Include(Customers => Customers.User).Where(x => x.IsDeleted == false && Status == CustomerStatus.Verified).ToListAsync();
        }

        public async Task<Customer> GetCustomer(int id)
        {
            return await _Context.Customers.Include(Customer => Customer.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Customer> GetCustomerByUserId(int UserId)
        {
            return await _Context.Customers.Include(Customer => Customer.User).FirstOrDefaultAsync(x => x.UserId == UserId);
        }
    }
}
