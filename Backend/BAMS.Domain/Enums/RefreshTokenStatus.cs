using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Enums
{
    public static class RefreshTokenStatus
    {
        public static string? RefreshTokenHash { get; set; }
        public static DateTime? RefreshTokenRevokedAt { get; set; }
        public static DateTime? RefreshTokenExpiresAt { get; set; }

    }
}
