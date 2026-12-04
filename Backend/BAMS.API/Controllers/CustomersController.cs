using BAMS.Application.DTOs.Requests.Customers;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomersService _customersService;

        public CustomersController(ICustomersService customersService)
        {
            _customersService = customersService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAllCustomersAsync()
        {
            var customers = await _customersService.GetAllCustomersAsync();
            if (customers == null || customers.Count == 0)
                return NotFound("No customers found.");
            return Ok(customers);
        }

        [HttpGet("{customerId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponseDto>> GetCustomerByIdAsync(int customerId)
        {
            if (customerId < 1)
                return BadRequest("Invalid customer ID.");

            var customer = await _customersService.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return NotFound("Customer not found.");

            return Ok(customer);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddCustomerAsync([FromBody] CreateCustomerRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Customer data is required.");

            try
            {
                var customerId = await _customersService.AddCustomerAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { customerId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{customerId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteCustomerAsync(int customerId)
        {
            if (customerId < 1)
                return BadRequest("Invalid customer ID.");

            var deleted = await _customersService.DeleteCustomerAsync(customerId);
            return deleted ? Ok("Customer deleted successfully.") : NotFound("Customer not found.");
        }

        [HttpGet("by-person/{personId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetCustomersByPersonIdAsync(int personId)
        {
            if (personId < 1)
                return BadRequest("Invalid person ID.");

            var customers = await _customersService.GetCustomersByPersonIdAsync(personId);
            if (customers == null || customers.Count == 0)
                return NotFound("No customers found for this person.");
            return Ok(customers);
        }
    }
}
