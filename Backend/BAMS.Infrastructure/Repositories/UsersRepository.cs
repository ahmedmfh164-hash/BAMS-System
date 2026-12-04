using Microsoft.EntityFrameworkCore;
using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using BAMS.Application.Interfaces.Repositories;

namespace BAMS.Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly BAMSDbContext _context;

        public UsersRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User> AddUserAsync(User user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == user.UserName);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Username is invalid.");
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateUserAsync(User updatedUser)
        {
            var user = await _context.Users.FindAsync(updatedUser.UserId);
            if (user == null)
            {
                return null;
            }
            user.UserName = updatedUser.UserName;
            user.PasswordHash = updatedUser.PasswordHash;
            user.PersonId = updatedUser.PersonId;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsUserExist(int userId)
        {
            return await _context.Users.AnyAsync(u => u.UserId == userId);
        }

        public async Task<List<User>> SearchUserAsync(string searchTerm)
        {
            return await _context.Users
                .Where(u => u.UserName.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.People.Email==email);
        }

        public async Task<User> GetUserByPersonIdAsync(int personId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.PersonId == personId);
        }


    }
}
