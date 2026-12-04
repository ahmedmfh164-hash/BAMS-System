using BAMS.Domain.Entites;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IUsersRepository
    {
        public Task<List<User>> GetAllUsersAsync();
        public Task<User> GetUserByIdAsync(int userId);
        public Task<User> AddUserAsync(User user);
        public Task<User> UpdateUserAsync(User updatedUser);
        public Task<bool> DeleteUserAsync(int userId);
        public Task<bool> IsUserExist(int userId);
        public Task<User> GetUserByUsernameAsync(string username);
        public Task<User?> GetUserByEmailAsync(string email);
        public Task<User> GetUserByPersonIdAsync(int personId);
    }
}
