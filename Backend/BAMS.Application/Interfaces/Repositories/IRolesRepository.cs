using BAMS.Domain.Entites;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IRolesRepository
    {
        public Task<List<Role>> GetAllRolesAsync();
        public Task<Role> GetRoleByIdAsync(int roleId);
        public Task<int> AddRoleAsync(Role role);
        public Task<bool> UpdateRoleAsync(Role role);
        public Task<bool> DeleteRoleAsync(int roleId);
        public Task<bool> RoleExistsAsync(int roleId);
        public Task<bool> RoleExistsAsync(string roleName);

    }
}
