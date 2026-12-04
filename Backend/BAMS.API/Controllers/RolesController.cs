using BAMS.Application.DTOs.Requests.Roles;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRolesService _rolesService;

        public RolesController(IRolesService rolesService)
        {
            _rolesService = rolesService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<RoleResponseDto>>> GetAllRolesAsync()
        {
            var roles = await _rolesService.GetAllRolesAsync();
            if (roles == null || roles.Count == 0)
                return NotFound("No roles found.");
            return Ok(roles);
        }

        [HttpGet("{roleId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleResponseDto>> GetRoleByIdAsync(int roleId)
        {
            if (roleId < 1)
                return BadRequest("Invalid role ID.");

            var role = await _rolesService.GetRoleByIdAsync(roleId);
            if (role == null)
                return NotFound("Role not found.");

            return Ok(role);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddRoleAsync([FromBody] CreateRoleRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Role data is required.");

            try
            {
                var roleId = await _rolesService.AddRoleAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { roleId });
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
        public async Task<ActionResult> UpdateRoleAsync([FromBody] UpdateRoleRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Role data is required.");

            try
            {
                var updated = await _rolesService.UpdateRoleAsync(dto);
                return updated ? Ok("Role updated successfully.") : NotFound("Role not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{roleId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteRoleAsync(int roleId)
        {
            if (roleId < 1)
                return BadRequest("Invalid role ID.");

            try
            {
                var deleted = await _rolesService.DeleteRoleAsync(roleId);
                return deleted ? Ok("Role deleted successfully.") : NotFound("Role not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("exists/{roleId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> RoleExistsByIdAsync(int roleId)
        {
            if (roleId < 1)
                return BadRequest("Invalid role ID.");

            return Ok(await _rolesService.RoleExistsAsync(roleId));
        }

        [HttpGet("exists-by-name")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> RoleExistsByNameAsync([FromQuery] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("Role name is required.");

            return Ok(await _rolesService.RoleExistsAsync(roleName));
        }
    }
}
