using BAMS.Domain.Entites;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.DTOs.Requests.Customers;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Mappers;

namespace BAMS.Application.Services
{
    public class CustomersService:ICustomersService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomersService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<List<CustomerResponseDto>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllCustomersAsync();
        }

        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId)
        {
            return await _customerRepository.GetCustomerByIdAsync(customerId);
        }

        public async Task<int> AddCustomerAsync(CreateCustomerRequestDto dto)
        {
            try
            {
                var customer = dto.ToEntity();

                customer.CustomerId= await _customerRepository.AddCustomerAsync(customer);

                return customer.CustomerId;
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

        }

        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            return await _customerRepository.DeleteCustomerAsync(customerId);
        }

        public async Task<List<CustomerResponseDto>> GetCustomersByPersonIdAsync(int personId)
        {
            return await _customerRepository.GetCustomersByPersonIdAsync(personId);
        }

    }
}
