using DocketBasicAssignmentAdditional.Database;
using DocketBasicAssignmentAdditional.Models;

namespace DocketBasicAssignmentAdditional.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly List<Customer> _customers;

        private readonly CustomerDbContext _customerDbContext;
        public CustomerService(CustomerDbContext customerDbContext)
        {
            _customerDbContext = customerDbContext;

            _customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    CustomerName = "John"
                },
                new Customer
                {
                    CustomerId = 2,
                    CustomerName = "David"
                }
            };
        }

        public List<Customer> GetCustomers()
        {
            //return await this._customerDbContext.Customers.ToListAsync();
            return _customers;
        }

        public Customer GetCustomerById(int customerId)
        {
            return _customers.SingleOrDefault(x => x.CustomerId == customerId);
        }

        public void AddCustomer(Customer customer)
        {
            _customers.Add(customer);
        }

        public bool UpdateCustomer(int customerId, Customer customer)
        {
            var existingCustomer =
                _customers.SingleOrDefault(x => x.CustomerId == customerId);

            if (existingCustomer == null)
            {
                return false;
            }

            existingCustomer.CustomerName = customer.CustomerName;

            return true;
        }

        public bool DeleteCustomer(int customerId)
        {
            var customer =
                _customers.SingleOrDefault(x => x.CustomerId == customerId);

            if (customer == null)
            {
                return false;
            }

            _customers.Remove(customer);

            return true;
        }
    }
}
