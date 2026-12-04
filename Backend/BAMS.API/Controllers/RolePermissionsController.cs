using BAMS.Application.DTOs.Requests.RolePermissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IRolePermissionService _rolePermissionService;

        public RolePermissionsController(
            IRolePermissionService rolePermissionService)
        {
            _rolePermissionService = rolePermissionService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<RolePermissionResponseDto>>>
            GetAllRolePermissionsAsync()
        {
            var rolePermissions =
                await _rolePermissionService.GetAllAsync();

            if (rolePermissions == null || rolePermissions.Count == 0)
                return NotFound("No role permissions found.");

            return Ok(rolePermissions);
        }

        [HttpGet("{roleId:int}/{permissionId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RolePermissionResponseDto>>
            GetRolePermissionAsync(int roleId, int permissionId)
        {
            if (roleId < 1 || permissionId < 1)
                return BadRequest("Invalid role ID or permission ID.");

            var rolePermission =
                await _rolePermissionService.GetByPermissionIdAndRoleIdAsync(roleId, permissionId);

            if (rolePermission == null)
                return NotFound("Role permission not found.");

            return Ok(rolePermission);
        }

        [HttpGet("by-role/{roleId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<RolePermissionResponseDto>>> GetRolePermissionsByRoleIdAsync(int roleId)
        {
            if (roleId < 1)
                return BadRequest("Invalid role ID.");

            var rolePermissions =
                await _rolePermissionService.GetByRoleIdAsync(
                    roleId);

            if (rolePermissions == null || rolePermissions.Count == 0)
                return NotFound("No permissions found for this role.");

            return Ok(rolePermissions);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddRolePermissionAsync([FromBody] CreateRolePermissionDto dto)
        {
            if (dto == null)
                return BadRequest("Role permission data is required.");

            try
            {
                var added =
                    await _rolePermissionService.AddAsync(dto);

                return added !=null
                    ? StatusCode(
                        StatusCodes.Status201Created,
                        "Role permission added successfully.")
                    : BadRequest("Unable to add role permission.");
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
        public async Task<ActionResult> UpdateRolePermissionAsync([FromBody] UpdateRolePermissionDto dto)
        {
            if (dto == null)
                return BadRequest("Role permission data is required.");

            try
            {
                var updated =
                    await _rolePermissionService.UpdateAsync(dto);

                return updated
                    ? Ok("Role permission updated successfully.")
                    : NotFound("Role permission not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{roleId:int}/{permissionId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteRolePermissionAsync(int roleId, int permissionId)
        {
            if (roleId < 1 || permissionId < 1)
                return BadRequest("Invalid role ID or permission ID.");

            var deleted =
                await _rolePermissionService.DeleteAsync(
                    roleId, permissionId);

            return deleted
                ? Ok("Role permission deleted successfully.")
                : NotFound("Role permission not found.");
        }
    }
}