using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IServicesRepository
    {
        public Task<List<Service>> GetAllServicesAsync();
        public Task<Service> GetServiceByIdAsync(int serviceId);
        public Task<int> AddServiceAsync(Service service);
        public Task<bool> UpdateServiceAsync(Service service);
        public Task<bool> DeleteServiceAsync(int serviceId);
        public Task<List<Service>> GetServicesByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        public Task<List<Service>> SearchServicesAsync(string searchTerm);
        public Task<List<Service>> GetServicesByActiveAsync(bool isActive);

    }
}
