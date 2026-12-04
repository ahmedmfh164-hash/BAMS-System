using Microsoft.EntityFrameworkCore;
using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using BAMS.Application.Interfaces.Repositories;

namespace BAMS.Infrastructure.Repositories
{
    public class ServicesRepository : IServicesRepository
    {
        private readonly BAMSDbContext _context;

        public ServicesRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<Service>> GetAllServicesAsync()
        {
            return await _context.Services.ToListAsync();
        }

        public async Task<Service> GetServiceByIdAsync(int serviceId)
        {
            return await _context.Services.FindAsync(serviceId);
        }

        public async Task<int> AddServiceAsync(Service service)
        {
            var existingService = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceName == service.ServiceName );

            if (existingService != null)
            {
                throw new InvalidOperationException($"A service with serviceId {existingService.ServiceId} already exists.");
            }

            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return service.ServiceId;
        }

        public async Task<bool> UpdateServiceAsync(Service service)
        {
            var existingService = await _context.Services.FindAsync(service.ServiceId);
            if (existingService == null)
            {
                return false;
            }

            _context.Services.Update(service);

           int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteServiceAsync(int serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service != null)
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Service>> SearchServicesAsync(string searchTerm)
        {
            return await _context.Services
                .Where(s => s.ServiceName.Contains(searchTerm) || s.Description.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<List<Service>> GetServicesByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Services
                .Where(s => s.Price >= minPrice && s.Price <= maxPrice)
                .ToListAsync();
        }

        public async Task<List<Service>> GetServicesByActiveAsync(bool isActive)
        {
            return await _context.Services
                .Where(s => s.IsActive == Convert.ToByte(isActive))
                .ToListAsync();
        }

    }
}
