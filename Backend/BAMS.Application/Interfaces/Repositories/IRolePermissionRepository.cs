using BAMS.Domain.Entities;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IRolePermissionRepository
    {
        Task<List<RolePermission>> GetAllAsync();

        Task<RolePermission?> GetByIdAsync(int roleId, int permissionId);

        Task<List<RolePermission>> GetByRoleIdAsync(int roleId);

        Task<List<RolePermission>> GetByPermissionIdAsync(int permissionId);

        Task<bool> ExistsAsync(int roleId, int permissionId);

        Task<RolePermission> AddAsync(RolePermission rolePermission);

        Task<bool> UpdateAsync(RolePermission rolePermission);

        Task<bool> DeleteAsync(int roleId, int permissionId);

        Task<RolePermission?> GetPermissionAsync(RolePermission rp);
    }
}
