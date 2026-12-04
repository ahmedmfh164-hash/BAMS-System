namespace BAMS.Application.DTOs.Responses
{
    public sealed record RolePermissionResponseDto
    {
        public int RoleId { get; set; }

        public int PermissionId { get; set; }

        public bool FullControl { get; set; }
    }
}
