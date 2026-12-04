using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Responses
{
    public sealed record AppointmentResponseDto
    {
        public int AppointmentId { get; set; }
        public string EmployeeName { get; set; }
        public string CustomerName { get; set; }
        public string ServiceName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }

    }
}
