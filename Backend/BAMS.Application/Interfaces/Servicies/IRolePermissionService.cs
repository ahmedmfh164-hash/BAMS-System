using BAMS.Application.DTOs.Requests.RolePermissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Core.Enums;
using BAMS.Domain.Entities;

namespace BAMS.Application.Interfaces.Services
{
    public interface IRolePermissionService
    {
        Task<List<RolePermissionResponseDto>> GetAllAsync();

        Task<RolePermissionResponseDto?> GetByPermissionIdAndRoleIdAsync(int roleId, int permissionId);

        Task<List<RolePermissionResponseDto>> GetByRoleIdAsync(int roleId);

        Task<List<RolePermissionResponseDto>> GetByPermissionIdAsync(int permissionId);

        Task<RolePermissionResponseDto?> AddAsync(CreateRolePermissionDto dto);

        Task<bool> UpdateAsync(UpdateRolePermissionDto dto);

        Task<bool> DeleteAsync(int roleId, int permissionId);
       Task<RolePermission?> GetPermissionAsync(string RoleName,string module,string action);
    }
}
