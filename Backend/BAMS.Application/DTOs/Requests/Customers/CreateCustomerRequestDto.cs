using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.DTOs.Requests.Customers
{
    public sealed record CreateCustomerRequestDto
    {
        public int PersonId { get; init; }

    }
}
