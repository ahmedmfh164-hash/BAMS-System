using BAMS.Application.DTOs.Requests.Users;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Mappers;
using BAMS.Domain.Entites;

namespace BAMS.Application.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _userRepository;

        public UsersService(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync() ?? new List<User>();
            return users.Select(u => u.ToResponseDto()).ToList();
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            return user?.ToResponseDto();
        }

        public async Task<UserResponseDto> AddUserAsync(CreateUserRequestDto createUserRequest)
        {
            var user = createUserRequest.ToEntity();
            User addedUser;

            try
            {
                addedUser = await _userRepository.AddUserAsync(user);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the user.", ex);
            }

            return addedUser.ToResponseDto();
        }

        public async Task<UserResponseDto?> UpdateUserAsync(UpdateUserRequestDto updateUserRequest)
        {
            var updatedUser = updateUserRequest.ToEntity();
            var user = await _userRepository.UpdateUserAsync(updatedUser);
            return user?.ToResponseDto();
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            return await _userRepository.DeleteUserAsync(userId);
        }

        public async Task<bool> IsUserExist(int userId)
        {
            return await _userRepository.IsUserExist(userId);
        }

        public async Task<UserResponseDto?> GetUserByUsernameAsync(string username)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);
            return user?.ToResponseDto();
        }

          public async Task<UserResponseDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            return user?.ToResponseDto();
        }

        public async Task<UserResponseDto?> GetUserByPersonIdAsync(int personId)
        {
            var user = await _userRepository.GetUserByPersonIdAsync(personId);
            return user?.ToResponseDto();
        }

    }
}
