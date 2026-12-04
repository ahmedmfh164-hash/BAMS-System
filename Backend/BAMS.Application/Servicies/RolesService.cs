using BAMS.Application.Interfaces.Repositories;
using BAMS.Domain.Entites;
using BAMS.Application.Mappers;
using BAMS.Application.DTOs.Requests.Roles;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;

namespace BAMS.Application.Services
{
    public class RolesService : IRolesService
    {
        private readonly IRolesRepository _rolesRepository;

        public RolesService(IRolesRepository rolesRepository)
        {
            _rolesRepository = rolesRepository;
        }

        public async Task<List<RoleResponseDto>> GetAllRolesAsync()
        {
            var roles = await _rolesRepository.GetAllRolesAsync() ?? new List<Role>();
            return roles.Select(r => r.ToResponseDto()).ToList();
        }

        public async Task<RoleResponseDto?> GetRoleByIdAsync(int roleId)
        {
            var role = await _rolesRepository.GetRoleByIdAsync(roleId);
            return role?.ToResponseDto();
        }

        public async Task<int> AddRoleAsync(CreateRoleRequestDto dto)
        {
            var role = dto.ToEntity();
              try
            {
            return await _rolesRepository.AddRoleAsync(role);
                  }
            catch (InvalidOperationException ex)
            {
                throw new Exception($"Error adding role: {ex.Message}");

            }
        }

        public async Task<bool> UpdateRoleAsync(UpdateRoleRequestDto dto)
        {
            var role = dto.ToEntity();
            try
            {
                return await _rolesRepository.UpdateRoleAsync(role);
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception($"Error updating role: {ex.Message}");

            }

        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            try
            {
                return await _rolesRepository.DeleteRoleAsync(roleId);
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception($"Error deleting role: {ex.Message}");
            }

        }

        public async Task<bool> RoleExistsAsync(int roleId)
        {
            return await _rolesRepository.RoleExistsAsync(roleId);
        }

        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _rolesRepository.RoleExistsAsync(roleName);
        }

    }
}
