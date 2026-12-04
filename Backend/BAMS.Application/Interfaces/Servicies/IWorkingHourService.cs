using BAMS.Application.DTOs.Requests.WorkingHours;
using BAMS.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Interfaces.Services
{
    public interface IWorkingHourService
    {
        public Task<List<WorkingHourResponseDto>> GetAllWorkingHoursAsync();
        public Task<WorkingHourResponseDto> GetEmployeeByIdAsync(int employeeId);
        public Task<int> AddWorkingHourAsync(CreateWorkingHourRequestDto dto);
        public Task<bool> UpdateWorkingHourAsync(UpdateWorkingHourRequestDto dto);
        public Task<bool> DeleteWorkingHourAsync(int employeeId);
        public Task<List<WorkingHourResponseDto>> GetActiveWorkingHoursAsync();


    }
}
