using BAMS.Application.DTOs.Requests.Services;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Application.Interfaces.Services
{
    public interface IServicesService
    {
        public Task<List<ServiceResponseDto>> GetAllServicesAsync();
        public Task<ServiceResponseDto> GetServiceByIdAsync(int serviceId);
        public Task<int> AddServiceAsync(CreateServiceRequestDto createServiceRequestDto);
        public Task<bool> UpdateServiceAsync(UpdateServiceRequestDto updateServiceRequestDto);
        public Task<bool> DeleteServiceAsync(int serviceId);
        public Task<List<ServiceResponseDto>> GetServicesByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        public Task<List<ServiceResponseDto>> SearchServicesAsync(string searchTerm);
        public Task<List<ServiceResponseDto>> GetServicesByActiveAsync(bool isActive);


    }
}
