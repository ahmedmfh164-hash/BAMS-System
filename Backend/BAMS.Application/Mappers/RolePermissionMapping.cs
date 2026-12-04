using BAMS.Application.DTOs.Requests.RolePermissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entities;

namespace BAMS.Application.Mappers
{
    public static class RolePermissionMapping
    {
        public static RolePermission ToEntity(this CreateRolePermissionDto dto)
        {
            return new RolePermission
            {
                RoleId = dto.RoleId,
                PermissionId = dto.PermissionId,
                FullControl = dto.FullControl
            };
        }

        public static RolePermission ToEntity(
            this UpdateRolePermissionDto dto)
        {
            return new RolePermission
            {
                FullControl = dto.FullControl
            };
        }

        public static RolePermissionResponseDto ToResponseDto(
            this RolePermission rolePermission)
        {
            return new RolePermissionResponseDto
            {
                RoleId = rolePermission.RoleId,
                PermissionId = rolePermission.PermissionId,
                FullControl = rolePermission.FullControl
            };
        }

        public static List<RolePermissionResponseDto> ToResponseDto(
            this IEnumerable<RolePermission> rolePermissions)
        {
            return rolePermissions
                .Select(rp => rp.ToResponseDto())
                .ToList();
        }
    }
}
