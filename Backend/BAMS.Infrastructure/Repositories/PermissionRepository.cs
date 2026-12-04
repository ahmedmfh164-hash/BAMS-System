using BAMS.Application.Interfaces.Repositories;
using BAMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BAMS.Infrastructure.Data;

namespace BAMS.Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly BAMSDbContext _context;

        public PermissionRepository(BAMSDbContext context) => _context = context;

        public async Task<List<Permission>> GetAllAsync() =>
            await _context.Permissions.AsNoTracking().OrderBy(p => p.PermissionId).ToListAsync();

        public async Task<Permission?> GetByIdAsync(int id) =>
            await _context.Permissions.FirstOrDefaultAsync(p => p.PermissionId == id);

        public async Task<Permission?> GetByModuleAndActionAsync(string module, string action) =>
            await _context.Permissions.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Module == module && p.Action == action);

        public async Task<bool> ExistsAsync(string module, string action, int? excludedPermissionId = null) =>
            await _context.Permissions.AnyAsync(p =>
                p.Module == module && p.Action == action &&
                (!excludedPermissionId.HasValue || p.PermissionId != excludedPermissionId.Value));

        public async Task<Permission> AddAsync(Permission permission)
        {
             var existing = _context.Permissions.AnyAsync(p=>p.Module==permission.Module&&p.Action==permission.Action);

            if (existing!=null)
                throw new InvalidOperationException($"An permission already exists.");

            await _context.Permissions.AddAsync(permission);
            await _context.SaveChangesAsync();
            return permission;
        }

        public async Task<bool> UpdateAsync(Permission permission)
        {
              var entity = await _context.RolePermissions.FirstOrDefaultAsync(p =>p.PermissionId ==permission.PermissionId);

            if (entity is null)
                return false;

            _context.Permissions.Update(permission);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.PermissionId == id);
            if (permission is null) return false;
            _context.Permissions.Remove(permission);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
