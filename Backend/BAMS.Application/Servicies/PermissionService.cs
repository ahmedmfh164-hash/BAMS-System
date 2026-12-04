using BAMS.Application.DTOs.Requests.Permissions;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Mappers;

namespace BAMS.Application.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repository;

        public PermissionService(IPermissionRepository repository) => _repository = repository;

        public async Task<List<PermissionResponseDto>> GetAllAsync() =>
            (await _repository.GetAllAsync()).ToResponseDto();

        public async Task<PermissionResponseDto?> GetByIdAsync(int id)
        {
            var permission = await _repository.GetByIdAsync(id);
            return permission?.ToResponseDto();
        }

        public async Task<PermissionResponseDto?> GetByModuleAndActionAsync(string module, string action)
        {
            var permission = await _repository.GetByModuleAndActionAsync(module.Trim(), action.Trim());
            return permission?.ToResponseDto();
        }

        public async Task<PermissionResponseDto?> AddAsync(CreatePermissionDto dto)
        {
          
            var module = dto.Module.Trim();
            var action = dto.Action.Trim();
            if (await _repository.ExistsAsync(module, action)) return null;

            var entity = new CreatePermissionDto { Module = module, Action = action }.ToEntity();
            return (await _repository.AddAsync(entity)).ToResponseDto();
        }

        public async Task<bool> UpdateAsync(UpdatePermissionDto dto)
        {

            var permission=dto.ToEntity();
            return await _repository.UpdateAsync(permission);
        }

        public async Task<bool> DeleteAsync(int id) =>
            await _repository.DeleteAsync(id);
    }
}
