using BAMS.Application.DTOs.Requests.Permissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionsController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PermissionResponseDto>>>
            GetAllPermissionsAsync()
        {
            var permissions = await _permissionService.GetAllAsync();

            if (permissions == null || permissions.Count == 0)
                return NotFound("No permissions found.");

            return Ok(permissions);
        }

        [HttpGet("{permissionId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PermissionResponseDto>>
            GetPermissionByIdAsync(int permissionId)
        {
            if (permissionId < 1)
                return BadRequest("Invalid permission ID.");

            var permission =
                await _permissionService.GetByIdAsync(permissionId);

            if (permission == null)
                return NotFound("Permission not found.");

            return Ok(permission);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddPermissionAsync([FromBody] CreatePermissionDto dto)
        {
            if (dto == null)
                return BadRequest("Permission data is required.");

            try
            {
                var permissionId =
                    await _permissionService.AddAsync(dto);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new { permissionId });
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
        public async Task<ActionResult> UpdatePermissionAsync([FromBody] UpdatePermissionDto dto)
        {
            if (dto == null)
                return BadRequest("Permission data is required.");

            try
            {
                var updated =
                    await _permissionService.UpdateAsync(dto);

                return updated
                    ? Ok("Permission updated successfully.")
                    : NotFound("Permission not found.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{permissionId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePermissionAsync(int permissionId)
        {
            if (permissionId < 1)
                return BadRequest("Invalid permission ID.");

            var deleted =
                await _permissionService.DeleteAsync(permissionId);

            return deleted
                ? Ok("Permission deleted successfully.")
                : NotFound("Permission not found.");
        }
    }
}