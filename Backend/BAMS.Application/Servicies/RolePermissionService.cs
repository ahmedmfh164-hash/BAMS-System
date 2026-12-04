using BAMS.Application.DTOs.Requests.RolePermissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Mappers;
using BAMS.Core.Enums;
using BAMS.Domain.Entities;

namespace BAMS.Application.Services
{
    public class RolePermissionService : IRolePermissionService
    {
        private readonly IRolePermissionRepository _repository;

        public RolePermissionService(IRolePermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RolePermissionResponseDto>> GetAllAsync() =>
            (await _repository.GetAllAsync()).ToResponseDto();

        public async Task<RolePermissionResponseDto?> GetByPermissionIdAndRoleIdAsync(int roleId, int permissionId)
        {
            if (roleId <= 0 || permissionId <= 0)
                return null;

            var entity = await _repository.GetByIdAsync(roleId, permissionId);
            return entity?.ToResponseDto();
        }

        public async Task<List<RolePermissionResponseDto>> GetByRoleIdAsync(int roleId)
        {
            if (roleId <= 0)
                return new List<RolePermissionResponseDto>();

            return (await _repository.GetByRoleIdAsync(roleId)).ToResponseDto();
        }

        public async Task<List<RolePermissionResponseDto>> GetByPermissionIdAsync(int permissionId)
        {
            if (permissionId <= 0)
                return new List<RolePermissionResponseDto>();

            return (await _repository.GetByPermissionIdAsync(permissionId)).ToResponseDto();
        }

        public async Task<RolePermissionResponseDto?> AddAsync(CreateRolePermissionDto dto)
        {
            if (dto.RoleId <= 0 || dto.PermissionId <= 0)
                return null;

            if (await _repository.ExistsAsync(dto.RoleId, dto.PermissionId))
                return null;

            var entity = dto.ToEntity();
            return (await _repository.AddAsync(entity)).ToResponseDto();
        }

        public async Task<bool> UpdateAsync(UpdateRolePermissionDto dto)
        {
            if (dto.RoleId <= 0 || dto.PermissionId <= 0)
                return false;

            var entity = await _repository.GetByIdAsync(dto.RoleId , dto.PermissionId);
            if (entity is null)
                return false;

           entity= dto.ToEntity();
            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int roleId, int permissionId)
        {
            if (roleId <= 0 || permissionId <= 0)
                return false;

            return await _repository.DeleteAsync(roleId, permissionId);
        }

        public async Task<RolePermission?> GetPermissionAsync(string RoleName, string module,string action)
        {
             RolePermission rp=new RolePermission ();
            rp.Role.RoleName=RoleName;
            rp.Permission.Module=module.ToString();
            rp.Permission.Action=module.ToString();

            return await _repository.GetPermissionAsync(rp);

        }

       

    }
}
