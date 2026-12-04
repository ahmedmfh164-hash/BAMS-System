using BAMS.Application.DTOs.Responses;
using BAMS.Application.DTOs.Requests.Users;

namespace BAMS.Application.Interfaces.Services
{
    public interface IUsersService
    {
        public Task<UserResponseDto> AddUserAsync(CreateUserRequestDto request);
        public Task<UserResponseDto?> GetUserByIdAsync(int userId);
        public Task<List<UserResponseDto>> GetAllUsersAsync();
        public Task<UserResponseDto?> UpdateUserAsync(UpdateUserRequestDto request);
        public Task<bool> DeleteUserAsync(int userId);
        public Task<bool> IsUserExist(int userId);
        public Task<UserResponseDto?> GetUserByUsernameAsync(string username);
        public Task<UserResponseDto?> GetUserByEmailAsync(string email);
        public Task<UserResponseDto?> GetUserByPersonIdAsync(int personId);

    }
}
