using BAMS.Application.DTOs.Requests.Customers;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Application.Interfaces.Services
{
    public interface ICustomersService
    {
        public Task<List<CustomerResponseDto>> GetAllCustomersAsync();
        public Task<CustomerResponseDto> GetCustomerByIdAsync(int customerId);
        public Task<int> AddCustomerAsync(CreateCustomerRequestDto dto);
        public Task<bool> DeleteCustomerAsync(int customerId);
        public Task<List<CustomerResponseDto>> GetCustomersByPersonIdAsync(int personId);


    }
}
