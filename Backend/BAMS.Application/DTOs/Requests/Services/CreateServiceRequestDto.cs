using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Services
{
    public sealed record CreateServiceRequestDto
    {
        public string ServiceName { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public bool IsActive { get; init; }
        

    }
}
