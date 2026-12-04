using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IWorkingHourRepository
    {
        public Task<List<WorkingHour>> GetAllWorkingHourAsync();
        public Task<WorkingHour> GetWorkingHourByIdAsync(int workingHourId);
        public Task<int> AddWorkingHourAsync(WorkingHour workingHour);
        public Task<bool> UpdateWorkingHourAsync(WorkingHour workingHour);
        public Task<bool> DeleteWorkingHourAsync(int workingHourId);
        public Task<List<WorkingHour>> GetActiveWorkingHoursAsync();
    }
}
