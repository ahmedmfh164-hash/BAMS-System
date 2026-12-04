namespace BAMS.Application.DTOs.Responses
{
    public sealed record PermissionResponseDto
    {
        public int PermissionId { get; set; }
        public string Module { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }
}
