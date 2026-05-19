using CustomerManagementCrud6.Entity;
using CustomerManagementCrud6.Service.Definition;

using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers(
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var customers = await _service.GetAllAsync(page, pageSize);

                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            try
            {
                var customer = await _service.GetById(id);

                if (customer == null)
                {
                    return NotFound("Customer not found");
                }

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

       
        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer)
        {
            try
            {
                if (customer == null)
                {
                    return BadRequest("Customer data is invalid");
                }

                var result = await _service.Add(customer);

                return CreatedAtAction(
                    nameof(GetCustomerById),
                    new { id = result.Id },
                    result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(
            int id,
            Customer customer)
        {
            try
            {
                if (id != customer.Id)
                {
                    return BadRequest("Customer ID mismatch");
                }

                var existingCustomer = await _service.GetById(id);

                if (existingCustomer == null)
                {
                    return NotFound("Customer not found");
                }

                var updatedCustomer = await _service.Update(customer);

                return Ok(updatedCustomer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            try
            {
                var customer = await _service.GetById(id);

                if (customer == null)
                {
                    return NotFound("Customer not found");
                }

                var isDeleted = await _service.Delete(customer);

                if (!isDeleted)
                {
                    return BadRequest("Unable to delete customer");
                }

                return Ok("Customer deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}