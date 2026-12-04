using BAMS.Application.DTOs.Requests.Appointments;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            if (appointments == null || appointments.Count == 0)
                return NotFound("No appointments found.");
            return Ok(appointments);
        }

        [HttpGet("{appointmentId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentResponseDto>> GetAppointmentByIdAsync(int appointmentId)
        {
            if (appointmentId < 1)
                return BadRequest("Invalid appointment ID.");

            var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
            if (appointment == null)
                return NotFound("Appointment not found.");

            return Ok(appointment);
        }

        [HttpGet("by-employee/{employeeId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAppointmentByEmployeeIdAsync(int employeeId)
        {
            if (employeeId < 1)
                return BadRequest("Invalid employee ID.");

            var appointments = await _appointmentService.GetAppointmentByEmployeeIdAsync(employeeId);
            if (appointments == null || appointments.Count == 0)
                return NotFound("No appointments found for this employee.");
            return Ok(appointments);
        }

        [HttpGet("by-customer/{customerId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAppointmentByCustomerIdAsync(int customerId)
        {
            if (customerId < 1)
                return BadRequest("Invalid customer ID.");

            var appointments = await _appointmentService.GetAppointmentByCustomerIdAsync(customerId);
            if (appointments == null || appointments.Count == 0)
                return NotFound("No appointments found for this customer.");
            return Ok(appointments);
        }

        [HttpGet("by-service/{serviceId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAppointmentByServiceIdAsync(int serviceId)
        {
            if (serviceId < 1)
                return BadRequest("Invalid service ID.");

            var appointments = await _appointmentService.GetAppointmentByServiceIdAsync(serviceId);
            if (appointments == null || appointments.Count == 0)
                return NotFound("No appointments found for this service.");
            return Ok(appointments);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddAppointmentAsync([FromBody] CreateAppointmentRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Appointment data is required.");

            try
            {
                var appointmentId = await _appointmentService.AddAppointmentAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { appointmentId });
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
        public async Task<ActionResult> UpdateAppointmentAsync([FromBody] UpdateAppointmentRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Appointment data is required.");

            try
            {
                var updated = await _appointmentService.UpdateAppointmentAsync(dto);
                return updated ? Ok("Appointment updated successfully.") : NotFound("Appointment not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{appointmentId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteAppointmentAsync(int appointmentId)
        {
            if (appointmentId < 1)
                return BadRequest("Invalid appointment ID.");

            var deleted = await _appointmentService.DeleteAppointmentAsync(appointmentId);
            return deleted ? Ok("Appointment deleted successfully.") : NotFound("Appointment not found.");
        }

        [HttpGet("by-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAppointmentsByStatusAsync([FromQuery] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest("Status is required.");

            var appointments = await _appointmentService.GetAppointmentsByStatusAsync(status);
            if (appointments == null || appointments.Count == 0)
                return NotFound($"No appointments found with status '{status}'.");
            return Ok(appointments);
        }
    }
}
