using BAMS.Application.DTOs.Requests.Services;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;

namespace BAMS.Application.Mappers
{
    public static class ServiceMapping
    {
        public static Service ToEntity(this CreateServiceRequestDto dto)
        {
            return new Service
            {
                ServiceName = dto.ServiceName,
                Description = dto.Description,
                Price = dto.Price,
                IsActive = (byte)(dto.IsActive ? 1 : 0),
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Service ToEntity(this UpdateServiceRequestDto dto)
        {
            return new Service
            {
                ServiceId = dto.ServiceId,
                ServiceName = dto.ServiceName,
                Description = dto.Description,
                Price = dto.Price,
                IsActive = (byte)(dto.IsActive ? 1 : 0),
                CreatedAt = DateTime.UtcNow
            };
        }

        public static ServiceResponseDto ToResponseDto(this Service entity)
        {
            return new ServiceResponseDto
            {
                ServiceId = entity.ServiceId,
                ServiceName = entity.ServiceName,
                Description = entity.Description,
                Price = entity.Price,
                IsActive = entity.IsActive == 1,
                CreatedAt = entity.CreatedAt
            };
        }

    }
}
