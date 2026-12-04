using BAMS.Application.Interfaces.Repositories;
using BAMS.Domain.Entites;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.DTOs.Requests.Services;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Mappers;

namespace BAMS.Application.Services
{
    public class ServicesService : IServicesService
    {
        private readonly IServicesRepository _serviceRepository;

        public ServicesService(IServicesRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<List<ServiceResponseDto>> GetAllServicesAsync()
        {
            var services = await _serviceRepository.GetAllServicesAsync() ?? new List<Service>();
            return services.Select(s => s.ToResponseDto()).ToList();
        }

        public async Task<ServiceResponseDto?> GetServiceByIdAsync(int serviceId)
        {
            var service = await _serviceRepository.GetServiceByIdAsync(serviceId);
            return service?.ToResponseDto();
        }

        public async Task<int> AddServiceAsync(CreateServiceRequestDto service)
        {
            var serviceEntity = service.ToEntity();
            return await _serviceRepository.AddServiceAsync(serviceEntity);
        }

        public async Task<bool> UpdateServiceAsync(UpdateServiceRequestDto service)
        {
            var serviceEntity = service.ToEntity();
            return await _serviceRepository.UpdateServiceAsync(serviceEntity);
        }

        public async Task<bool> DeleteServiceAsync(int serviceId)
        {
            return await _serviceRepository.DeleteServiceAsync(serviceId);
        }

        public async Task<List<ServiceResponseDto>> GetServicesByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            var services = await _serviceRepository.GetServicesByPriceRangeAsync(minPrice, maxPrice) ?? new List<Service>();
            return services.Select(s => s.ToResponseDto()).ToList();
        }

        public async Task<List<ServiceResponseDto>> SearchServicesAsync(string searchTerm)
        {
            var services = await _serviceRepository.SearchServicesAsync(searchTerm) ?? new List<Service>();
            return services.Select(s => s.ToResponseDto()).ToList();
        }

        public async Task<List<ServiceResponseDto>> GetServicesByActiveAsync(bool isActive)
        {
            var services = await _serviceRepository.GetServicesByActiveAsync(isActive) ?? new List<Service>();
            return services.Select(s => s.ToResponseDto()).ToList();
        }

     

    }
}
