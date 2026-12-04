using Microsoft.EntityFrameworkCore;
using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using BAMS.Application.Interfaces.Repositories;

namespace BAMS.Infrastructure.Repositories
{
    public class RolesRepository : IRolesRepository
    {
        private readonly BAMSDbContext _context;

        public RolesRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Role> GetRoleByIdAsync(int roleId)
        {
            return await _context.Roles.FindAsync(roleId);
        }

        public async Task<int> AddRoleAsync(Role role)
        {
            var existingRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == role.RoleName);

            if (existingRole != null)
            {
                throw new InvalidOperationException($"A role with roleId '{role.RoleId}' already exists.");
            }

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role.RoleId;
        }

        public async Task<bool> UpdateRoleAsync(Role role)
        {
            var existingRole = await _context.Roles.FindAsync(role.RoleId);

            if (existingRole == null)
            {
                throw new InvalidOperationException($"Role with ID '{role.RoleId}' not found.");
            }

            existingRole.RoleName = role.RoleName;
            existingRole.Description = role.Description;

           int rowsAffected = await _context.SaveChangesAsync();
           return rowsAffected > 0;
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null)
            {
                throw new InvalidOperationException($"Role with ID '{roleId}' not found.");
            }

            _context.Roles.Remove(role);
          int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> RoleExistsAsync(int roleId)
        {
            return await _context.Roles.AnyAsync(r => r.RoleId == roleId);
        }

        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _context.Roles.AnyAsync(r => r.RoleName == roleName);
        }


    }
}
