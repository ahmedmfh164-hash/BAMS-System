using System.ComponentModel.DataAnnotations;

namespace BAMS.Application.DTOs.Requests.Permissions
{
    public sealed record UpdatePermissionDto
    {
        [Range(1, int.MaxValue)]
        public int PermissionId { get; set; }
        [Required, StringLength(100)]
        public string Module { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Action { get; set; } = string.Empty;
    }
}
