using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entites
{
    public partial class User
    {
        public int UserId { get; set; }
        public int PersonId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Person People { get; set; }
        public virtual Role Role { get; set; }

    }
}
