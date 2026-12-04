using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Appointments
{
    public sealed record UpdateAppointmentRequestDto
    {
        public int AppointmentId { get; set; }
         public int EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }

    }
}
