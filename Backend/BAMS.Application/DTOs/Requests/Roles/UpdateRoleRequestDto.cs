using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Roles
{
    public sealed record UpdateRoleRequestDto
    {
        public int RoleId { get; init; }
        public string RoleName { get; init; }
        public string? Description { get; init; }


    }
}
