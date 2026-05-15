using DocketBasicAssignmentAdditional.Models;
using DocketBasicAssignmentAdditional.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocketBasicAssignmentAdditional.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {

        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }


        [HttpGet]
        public IActionResult Get()
        {
            var customers = _customerService.GetCustomers();

            return Ok(customers);
        }


        [HttpGet("{customerId}")]
        public IActionResult GetCustomerById(int customerId)
        {
            var customer =
                _customerService.GetCustomerById(customerId);

            if (customer == null)
            {
                return NotFound($"Customer with Id {customerId} not found.");
            }

            return Ok(customer);
        }


        [HttpPost]
        public IActionResult Post([FromBody] Customer customer)
        {
            _customerService.AddCustomer(customer);

            return Ok($"Customer '{customer.CustomerName}' added successfully.");
        }

        [HttpPut("{customerId}")]
        public IActionResult Put(int customerId,
                                 [FromBody] Customer customer)
        {
            var updated =
                _customerService.UpdateCustomer(customerId, customer);

            if (!updated)
            {
                return NotFound($"Customer with Id {customerId} not found.");
            }

            return Ok($"Customer with Id {customerId} updated successfully.");
        }


        [HttpDelete("{customerId}")]
        public IActionResult Delete(int customerId)
        {
            var deleted =
                _customerService.DeleteCustomer(customerId);

            if (!deleted)
            {
                return NotFound($"Customer with Id {customerId} not found.");
            }

            return Ok($"Customer with Id {customerId} deleted successfully.");
        }
    }
}
