using System.ComponentModel.DataAnnotations;

namespace BAMS.Application.DTOs.Requests.RolePermissions
{
    public sealed record UpdateRolePermissionDto
    {
         [Range(1, int.MaxValue)]
        public int RoleId { get; set; }

        [Range(1, int.MaxValue)]
        public int PermissionId { get; set; }
        public bool FullControl { get; set; }
    }
}
