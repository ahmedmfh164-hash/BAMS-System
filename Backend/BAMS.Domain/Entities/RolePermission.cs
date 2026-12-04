using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entities
{
    public partial class RolePermission
    {
        public int PermissionId { get; set; }
        public int RoleId { get; set; }
        public bool FullControl { get; set; }

        public virtual Role Role { get; set; } = null!;
        public virtual Permission Permission { get; set; } = null!;

    }
}
