using DocketBasicAssignmentAdditional.Models;

namespace DocketBasicAssignmentAdditional.Services
{
    public interface ICustomerService
    {
        List<Customer> GetCustomers();

        Customer GetCustomerById(int customerId);

        void AddCustomer(Customer customer);

        bool UpdateCustomer(int customerId, Customer customer);

        bool DeleteCustomer(int customerId);
    }
}
