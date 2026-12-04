using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Responses
{
    public sealed record EmployeeResponseDto
    {
        public int EmployeeId { get; init; }
        public string EmployeeName { get; init; }
        public decimal Salary { get; init; }
        public byte IsActive { get; init; }
        public DateTime CreatedAt { get; init; }

    }
}
