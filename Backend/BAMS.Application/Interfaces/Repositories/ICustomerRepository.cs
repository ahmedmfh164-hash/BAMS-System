using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        public Task<List<CustomerResponseDto>> GetAllCustomersAsync();
        public Task<CustomerResponseDto> GetCustomerByIdAsync(int customerId);
        public Task<int> AddCustomerAsync(Customer customer);
        public Task<bool> DeleteCustomerAsync(int customerId);
        public Task<List<CustomerResponseDto>> GetCustomersByPersonIdAsync(int personId);


    }
}
