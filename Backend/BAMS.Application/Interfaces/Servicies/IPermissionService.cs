using BAMS.Application.DTOs.Requests.Permissions;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Application.Interfaces.Services
{
    public interface IPermissionService
    {
        Task<List<PermissionResponseDto>> GetAllAsync();
        Task<PermissionResponseDto?> GetByIdAsync(int id);
        Task<PermissionResponseDto?> GetByModuleAndActionAsync(string module, string action);
        Task<PermissionResponseDto?> AddAsync(CreatePermissionDto dto);
        Task<bool> UpdateAsync(UpdatePermissionDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
