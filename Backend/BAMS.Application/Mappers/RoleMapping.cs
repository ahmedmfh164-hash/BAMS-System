using BAMS.Application.DTOs.Requests.Roles;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;

namespace BAMS.Application.Mappers
{
    public static class RoleMapping
    {
        public static Role ToEntity(this CreateRoleRequestDto createRoleRequestDto)
        {
            return new Role
            {
                RoleName = createRoleRequestDto.RoleName,
                Description = createRoleRequestDto.Description,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Role ToEntity(this UpdateRoleRequestDto updateRoleRequestDto)
        {
            return new Role
            {
                RoleId= updateRoleRequestDto.RoleId,
                RoleName = updateRoleRequestDto.RoleName,
                Description = updateRoleRequestDto.Description
            };
        }

        public static RoleResponseDto ToResponseDto(this Role role)
        {
            return new RoleResponseDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            };
        }

    }
}
