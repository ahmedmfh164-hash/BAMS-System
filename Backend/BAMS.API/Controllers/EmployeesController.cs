using BAMS.Application.DTOs.Requests.Employees;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeesService _employeesService;

        public EmployeesController(IEmployeesService employeesService)
        {
            _employeesService = employeesService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllEmployeesAsync()
        {
            var employees = await _employeesService.GetAllEmployeesAsync();
            if (employees == null || employees.Count == 0)
                return NotFound("No employees found.");
            return Ok(employees);
        }

        [HttpGet("{employeeId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeByIdAsync(int employeeId)
        {
            if (employeeId < 1)
                return BadRequest("Invalid employee ID.");

            var employee = await _employeesService.GetEmployeeByIdAsync(employeeId);
            if (employee == null)
                return NotFound("Employee not found.");

            return Ok(employee);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddEmployeeAsync([FromBody] CreateEmployeeRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Employee data is required.");

            try
            {
                var employeeId = await _employeesService.AddEmployeeAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { employeeId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // The service accepts UpdateEmployeeRequestDto, which carries the update data.
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateEmployeeAsync([FromBody] UpdateEmployeeRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Employee data is required.");

            try
            {
                var updated = await _employeesService.UpdateEmployeeAsync(dto);
                return updated ? Ok("Employee updated successfully.") : NotFound("Employee not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{employeeId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployeeAsync(int employeeId)
        {
            if (employeeId < 1)
                return BadRequest("Invalid employee ID.");

            var deleted = await _employeesService.DeleteEmployeeAsync(employeeId);
            return deleted ? Ok("Employee deleted successfully.") : NotFound("Employee not found.");
        }

        [HttpGet("salary-range")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployeesBySalaryRangeAsync(
            [FromQuery] decimal minSalary, [FromQuery] decimal maxSalary)
        {
            if (minSalary < 0 || maxSalary < minSalary)
                return BadRequest("Invalid salary range.");

            var employees = await _employeesService.GetEmployeesBySalaryRangeAsync(minSalary, maxSalary);
            if (employees == null || employees.Count == 0)
                return NotFound("No employees found in this salary range.");
            return Ok(employees);
        }

        [HttpGet("active")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetActiveEmployeesAsync()
        {
            var employees = await _employeesService.GetActiveEmployeesAsync();
            if (employees == null || employees.Count == 0)
                return NotFound("No active employees found.");
            return Ok(employees);
        }
    }
}
