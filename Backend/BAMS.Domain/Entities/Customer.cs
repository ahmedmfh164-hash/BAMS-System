using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entites
{
    public partial class Customer
    {
        public int CustomerId { get; set; }
        public int PersonId { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Person People { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
