using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entities
{
    public partial class Permission
    {
        public int PermissionId { get; set; }
        public string Module { get; set; }
        public string Action { get; set; }

        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    }
}
