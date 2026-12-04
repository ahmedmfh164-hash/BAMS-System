using BAMS.Domain.Entities;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        Task<List<Permission>> GetAllAsync();
        Task<Permission?> GetByIdAsync(int id);
        Task<Permission?> GetByModuleAndActionAsync(string module, string action);
        Task<bool> ExistsAsync(string module, string action, int? excludedPermissionId = null);
        Task<Permission> AddAsync(Permission permission);
        Task<bool> UpdateAsync(Permission permission);
        Task<bool> DeleteAsync(int id);
    }
}
