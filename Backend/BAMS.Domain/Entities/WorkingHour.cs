using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Domain.Entites
{
    public partial class WorkingHour
    {
        public int WorkingHourId { get; set; }
        public int EmployeeId { get; set; }
        public string DayOfWeek { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public byte IsAvailable { get; set; }

        public virtual Employee Employee { get; set; }

    }
}
