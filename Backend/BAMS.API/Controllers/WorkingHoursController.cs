using BAMS.Application.DTOs.Requests.WorkingHours;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkingHoursController : ControllerBase
    {
        private readonly IWorkingHourService _workingHourService;

        public WorkingHoursController(IWorkingHourService workingHourService)
        {
            _workingHourService = workingHourService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<WorkingHourResponseDto>>> GetAllWorkingHoursAsync()
        {
            var workingHours = await _workingHourService.GetAllWorkingHoursAsync();
            if (workingHours == null || workingHours.Count == 0)
                return NotFound("No working hours found.");
            return Ok(workingHours);
        }

        // This calls the service method exactly as it exists in WorkingHourService.
        [HttpGet("{employeeId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkingHourResponseDto>> GetEmployeeByIdAsync(int employeeId)
        {
            if (employeeId < 1)
                return BadRequest("Invalid employee ID.");

            var workingHour = await _workingHourService.GetEmployeeByIdAsync(employeeId);
            if (workingHour == null)
                return NotFound("Working hour not found.");

            return Ok(workingHour);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddWorkingHourAsync([FromBody] CreateWorkingHourRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Working-hour data is required.");

            try
            {
                var workingHourId = await _workingHourService.AddWorkingHourAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { workingHourId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateWorkingHourAsync([FromBody] UpdateWorkingHourRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Working-hour data is required.");

            try
            {
                var updated = await _workingHourService.UpdateWorkingHourAsync(dto);
                return updated ? Ok("Working hour updated successfully.") : NotFound("Working hour not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // The service method's parameter is named employeeId, so this route follows that signature.
        [HttpDelete("{employeeId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteWorkingHourAsync(int employeeId)
        {
            if (employeeId < 1)
                return BadRequest("Invalid employee ID.");

            var deleted = await _workingHourService.DeleteWorkingHourAsync(employeeId);
            return deleted ? Ok("Working hour deleted successfully.") : NotFound("Working hour not found.");
        }

        [HttpGet("active")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<WorkingHourResponseDto>>> GetActiveWorkingHoursAsync()
        {
            var workingHours = await _workingHourService.GetActiveWorkingHoursAsync();
            if (workingHours == null || workingHours.Count == 0)
                return NotFound("No active working hours found.");
            return Ok(workingHours);
        }
    }
}
