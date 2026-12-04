using BAMS.API.Authorization;
using BAMS.Application.DTOs.Requests.Users;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using BAMS.Core.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        // GET: api/Users
        [HttpGet(Name = "GetAllUsersAsync")]
        //[HasPermission(PermissionModules.Users, PermissionAction.Read)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsersAsync()
        {
            var users = await _usersService.GetAllUsersAsync();
            if (users == null || !users.Any())
                return NotFound("No users found.");
            return Ok(users);
        }

        // GET: api/Users/5
        [HttpGet("{userId:int}", Name = "GetUserByIdAsync")]
        [HasPermission(PermissionModules.Users, PermissionAction.Read)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserResponseDto>> GetUserByIdAsync(int userId)
        {
            if (userId < 1)
                return BadRequest("Invalid user ID.");

            var user = await _usersService.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // POST: api/Users
        [HttpPost(Name = "AddUserAsync")]
        ////  [HasPermission(PermissionModules.Users, PermissionAction.Create)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserResponseDto>> AddUserAsync(
            [FromBody] CreateUserRequestDto dto)
        {
            if (dto == null ||
                dto.PersonId < 1 ||
                string.IsNullOrWhiteSpace(dto.UserName) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                dto.RoleId < 1 ||
                string.IsNullOrWhiteSpace(dto.Status))
            {
                return BadRequest("Invalid user data.");
            }

            try
            {
                var createdUser = await _usersService.AddUserAsync(dto);

                return CreatedAtRoute(
                    "GetUserByIdAsync",
                    new { userId = createdUser.UserId },
                    createdUser);
            }
            catch (Exception)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "An error occurred while creating the user.");
            }
        }

        // PUT: api/Users/5
        [HttpPut("{userId:int}", Name = "UpdateUserAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserResponseDto>> UpdateUserAsync(
            int userId,
            [FromBody] UpdateUserRequestDto dto)
        {
            if (userId < 1 ||
                dto == null ||
                dto.UserId != userId ||
                string.IsNullOrWhiteSpace(dto.UserName) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                dto.RoleId < 1 ||
                string.IsNullOrWhiteSpace(dto.Status))
            {
                return BadRequest("Invalid user data.");
            }

            var existingUser = await _usersService.GetUserByIdAsync(userId);

            if (existingUser == null)
                return NotFound("User not found.");

            var updatedUser = await _usersService.UpdateUserAsync(dto);

            if (updatedUser == null)
                return NotFound("User could not be updated.");

            return Ok(updatedUser);
        }

        // DELETE: api/Users/5
        [HttpDelete("{userId:int}", Name = "DeleteUserAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteUserAsync(int userId)
        {
            if (userId < 1)
                return BadRequest("Invalid user ID.");

            var deleted = await _usersService.DeleteUserAsync(userId);

            if (!deleted)
                return NotFound("User not found.");

            return Ok("User deleted successfully.");
        }

        // GET: api/Users/exists/5
        [HttpGet("exists/{userId:int}", Name = "IsUserExistAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsUserExistAsync(int userId)
        {
            if (userId < 1)
                return BadRequest("Invalid user ID.");

            var exists = await _usersService.IsUserExist(userId);

            if (!exists)
                return NotFound("User not found.");

            return Ok(true);
        }

        // GET: api/Users/by-username/john
        [HttpGet("by-username/{username}", Name = "GetUserByUsernameAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserResponseDto>> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest("Username is required.");

            var user = await _usersService.GetUserByUsernameAsync(username);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // GET: api/Users/by-person/5
        [HttpGet("by-person/{personId:int}", Name = "GetUserByPersonIdAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserResponseDto>> GetUserByPersonIdAsync(int personId)
        {
            if (personId < 1)
                return BadRequest("Invalid person ID.");

            var user = await _usersService.GetUserByPersonIdAsync(personId);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }
    }
}
