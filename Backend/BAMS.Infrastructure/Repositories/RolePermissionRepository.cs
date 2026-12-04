using BAMS.Application.Interfaces.Repositories;
using BAMS.Domain.Entites;
using BAMS.Domain.Entities;
using BAMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BAMS.Infrastructure.Repositories
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly BAMSDbContext _context;

        public RolePermissionRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<RolePermission>> GetAllAsync()
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .OrderBy(rp => rp.RoleId)
                .ThenBy(rp => rp.PermissionId)
                .ToListAsync();
        }

        public async Task<RolePermission?> GetByIdAsync(int roleId, int permissionId)
        {
            return await _context.RolePermissions
                .FirstOrDefaultAsync(rp =>
                    rp.RoleId == roleId && rp.PermissionId == permissionId);
        }

        public async Task<List<RolePermission>> GetByRoleIdAsync(int roleId)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Where(rp => rp.RoleId == roleId)
                .OrderBy(rp => rp.PermissionId)
                .ToListAsync();
        }

        public async Task<List<RolePermission>> GetByPermissionIdAsync(int permissionId)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Where(rp => rp.PermissionId == permissionId)
                .OrderBy(rp => rp.RoleId)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int roleId, int permissionId)
        {
            return await _context.RolePermissions.AnyAsync(rp =>
                rp.RoleId == roleId && rp.PermissionId == permissionId);
        }

        public async Task<RolePermission?> AddAsync(RolePermission rolePermission)
        {
            var existing = _context.RolePermissions.AnyAsync(e=>e.PermissionId==rolePermission.
            PermissionId&&e.RoleId== rolePermission.RoleId);

            if (existing!=null)
                throw new InvalidOperationException($"An role permission already exists.");

            await _context.RolePermissions.AddAsync(rolePermission);
            await _context.SaveChangesAsync();
            return rolePermission;
        }

        public async Task<bool> UpdateAsync(RolePermission rolePermission)
        {
              var entity = await _context.RolePermissions.FirstOrDefaultAsync(rp =>
                rp.RoleId == rolePermission.RoleId && rp.PermissionId == rolePermission.PermissionId);

            if (entity is null)
                return false;

            _context.RolePermissions.Update(rolePermission);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int roleId, int permissionId)
        {
            var entity = await _context.RolePermissions.FirstOrDefaultAsync(rp =>
                rp.RoleId == roleId && rp.PermissionId == permissionId);

            if (entity is null)
                return false;

            _context.RolePermissions.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<RolePermission?> GetPermissionAsync(RolePermission rp)
        {
            var isExist = _context.RolePermissions.Where(e => e.Permission.Module==rp.Permission.Module&&e.Permission.Action==rp.Permission.Action
            &&e.Role.RoleName==rp.Role.RoleName).FirstOrDefault();

            return isExist;
        }

    }
}
