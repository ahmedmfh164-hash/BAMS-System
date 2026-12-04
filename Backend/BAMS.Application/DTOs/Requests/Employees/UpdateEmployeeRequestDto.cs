using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Employees
{
    public sealed record UpdateEmployeeRequestDto
    {
        public int EmployeeId { get; init; }
        public decimal Salary { get; init; }
        public byte IsActive { get; init; }
    }
}
