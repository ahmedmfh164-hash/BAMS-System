using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Employees
{
    public sealed record CreateEmployeeRequestDto
    {
        public int PersonId { get; init; }
        public decimal Salary { get; init; }
        public byte IsActive { get; init; }
        

    }
}
