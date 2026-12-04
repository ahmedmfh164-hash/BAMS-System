using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entites
{
    public partial class Employee
    {
        public int EmployeeId { get; set; }
        public int PersonId { get; set; }
        public decimal Salary { get; set; }
        public byte IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual Person People { get; set; }
        public virtual ICollection<WorkingHour> WorkingHours { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
