using BAMS.Application.DTOs.Requests.WorkingHours;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Mappers;
using BAMS.Domain.Entites;

namespace BAMS.Application.Services
{
    public class WorkingHourService:IWorkingHourService
    {
        private readonly IWorkingHourRepository _workingHoursRepository;

        public WorkingHourService(IWorkingHourRepository workingHoursRepository)
        {
            _workingHoursRepository = workingHoursRepository;
        }

        public async Task<List<WorkingHourResponseDto>> GetAllWorkingHoursAsync()
        {
            var workingHours = await _workingHoursRepository.GetAllWorkingHourAsync() ?? new List<WorkingHour>();
            return workingHours.Select(e => e.ToResponseDto()).ToList();
        }

        public async Task<WorkingHourResponseDto?> GetEmployeeByIdAsync(int employeeId)
        {
            var employee = await _workingHoursRepository.GetWorkingHourByIdAsync(employeeId);
            return employee?.ToResponseDto();
        }


        public async Task<int> AddWorkingHourAsync(CreateWorkingHourRequestDto dto)
        {
            try { 
             var workingHour = dto.ToEntity();
             workingHour.WorkingHourId = await _workingHoursRepository.AddWorkingHourAsync(workingHour);
             return workingHour.WorkingHourId;
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

        }

        public async Task<bool> UpdateWorkingHourAsync(UpdateWorkingHourRequestDto dto)
        {
            try
            {
                var workingHour = dto.ToEntity();
               return await _workingHoursRepository.UpdateWorkingHourAsync(workingHour);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public async Task<bool> DeleteWorkingHourAsync(int employeeId)
        {
            return await _workingHoursRepository.DeleteWorkingHourAsync(employeeId);
        }

        public async Task<List<WorkingHourResponseDto>> GetActiveWorkingHoursAsync()
        {
            var workingHours = await _workingHoursRepository.GetActiveWorkingHoursAsync() ?? new List<WorkingHour>();
            return workingHours.Select(e => e.ToResponseDto()).ToList();
        }

    }
}
