using BAMS.Application.DTOs.Requests.Services;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServicesService _servicesService;

        public ServicesController(IServicesService servicesService)
        {
            _servicesService = servicesService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetAllServicesAsync()
        {
            var services = await _servicesService.GetAllServicesAsync();
            if (services == null || services.Count == 0)
                return NotFound("No services found.");
            return Ok(services);
        }

        [HttpGet("{serviceId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ServiceResponseDto>> GetServiceByIdAsync(int serviceId)
        {
            if (serviceId < 1)
                return BadRequest("Invalid service ID.");

            var service = await _servicesService.GetServiceByIdAsync(serviceId);
            if (service == null)
                return NotFound("Service not found.");

            return Ok(service);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddServiceAsync([FromBody] CreateServiceRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Service data is required.");

            var serviceId = await _servicesService.AddServiceAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new { serviceId });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateServiceAsync([FromBody] UpdateServiceRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Service data is required.");

            var updated = await _servicesService.UpdateServiceAsync(dto);
            return updated ? Ok("Service updated successfully.") : NotFound("Service not found.");
        }

        [HttpDelete("{serviceId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteServiceAsync(int serviceId)
        {
            if (serviceId < 1)
                return BadRequest("Invalid service ID.");

            var deleted = await _servicesService.DeleteServiceAsync(serviceId);
            return deleted ? Ok("Service deleted successfully.") : NotFound("Service not found.");
        }

        [HttpGet("price-range")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetServicesByPriceRangeAsync(
            [FromQuery] decimal minPrice, [FromQuery] decimal maxPrice)
        {
            if (minPrice < 0 || maxPrice < minPrice)
                return BadRequest("Invalid price range.");

            var services = await _servicesService.GetServicesByPriceRangeAsync(minPrice, maxPrice);
            if (services == null || services.Count == 0)
                return NotFound("No services found in this price range.");
            return Ok(services);
        }

        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> SearchServicesAsync([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term is required.");

            var services = await _servicesService.SearchServicesAsync(searchTerm);
            if (services == null || services.Count == 0)
                return NotFound("No services matched your search.");
            return Ok(services);
        }

        [HttpGet("by-active-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetServicesByActiveAsync([FromQuery] bool isActive)
        {
            var services = await _servicesService.GetServicesByActiveAsync(isActive);
            if (services == null || services.Count == 0)
                return NotFound(isActive ? "No active services found." : "No inactive services found.");
            return Ok(services);
        }
    }
}
