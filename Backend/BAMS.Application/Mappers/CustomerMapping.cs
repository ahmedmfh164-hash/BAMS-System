using BAMS.Domain.Entites;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.DTOs.Requests.Customers;

namespace BAMS.Application.Mappers
{
    public static class CustomerMapping
    {
        public static Customer ToEntity(this CreateCustomerRequestDto createCustomerRequestDto)
        {
            return new Customer
            {
                PersonId = createCustomerRequestDto.PersonId,
                CreatedAt = DateTime.Now
            };
        }

        
   
    }
}
