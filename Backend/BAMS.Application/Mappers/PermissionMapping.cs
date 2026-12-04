using BAMS.Application.DTOs.Requests.Permissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entities;

namespace BAMS.Application.Mappers
{
    public static class PermissionMapping
    {
        public static Permission ToEntity(this CreatePermissionDto dto) =>
            new Permission { Module = dto.Module.Trim(), Action = dto.Action.Trim() };

        public static Permission ToEntity(this UpdatePermissionDto dto)
        {
            return new Permission
            {
                PermissionId=dto.PermissionId,
                Module = dto.Module.Trim(),
                Action = dto.Action.Trim()
            };

        }

        public static PermissionResponseDto ToResponseDto(this Permission permission) =>
            new PermissionResponseDto
            {
                PermissionId = permission.PermissionId,
                Module = permission.Module,
                Action = permission.Action
            };

        public static List<PermissionResponseDto> ToResponseDto(
            this IEnumerable<Permission> permissions) =>
            permissions.Select(p => p.ToResponseDto()).ToList();
    }
}
