using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Responses
{
    public sealed record UserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public int PersonId { get; set; }
        public int RoleId { get; set; }
        public string Status { get; set; }


    }
}
