using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Responses
{
    public sealed record ServiceResponseDto
    {
        public int ServiceId { get; init; }
        public string ServiceName { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }

    }
}
