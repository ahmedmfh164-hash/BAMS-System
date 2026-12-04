using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BAMSDbContext _context;

        public CustomerRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerResponseDto>> GetAllCustomersAsync()
        {
            return await _context.Customers.Select(c =>new CustomerResponseDto
            {
                CustomerId = c.CustomerId,
                CustomerName =$"{c.People.FirstName} {c.People.LastName}",
                CreatedAt = c.CreatedAt
            }).ToListAsync();
        }
        public async Task<CustomerResponseDto> GetCustomerByIdAsync(int customerId)
        {
            return await _context.Customers.Where(c => c.CustomerId == customerId).Select(c => new CustomerResponseDto
            {
                CustomerId = c.CustomerId,
                CustomerName = $"{c.People.FirstName} {c.People.LastName}",
                CreatedAt = c.CreatedAt
            }).FirstOrDefaultAsync();
        }

        public async Task<int> AddCustomerAsync(Customer customer)
        {
            var existingCustomer = await _context.Customers
                .FirstOrDefaultAsync(c => c.PersonId == customer.PersonId);

            if (existingCustomer != null)
            {
                throw new InvalidOperationException($"A customer with customerId {customer.CustomerId} already exists.");
            }

           _context.Customers.Add(customer);
           await _context.SaveChangesAsync();

            return customer.CustomerId;
        }

        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<CustomerResponseDto>> GetCustomersByPersonIdAsync(int personId)
        {
            return await _context.Customers
                .Where(c => c.PersonId == personId)
                .Select(c => new CustomerResponseDto
                {
                    CustomerId = c.CustomerId,
                    CustomerName = $"{c.People.FirstName} {c.People.LastName}",
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

    

    }
}
