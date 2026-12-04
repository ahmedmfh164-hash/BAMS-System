using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Responses
{
    public sealed record RoleResponseDto
    {
        public int RoleId { get; init; }
        public string RoleName { get; init; }
        public string? Description { get; init; }
        public DateTime CreatedAt { get; init; }

    }
}
