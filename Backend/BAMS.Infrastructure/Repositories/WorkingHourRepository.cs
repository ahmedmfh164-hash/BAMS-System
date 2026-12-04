using BAMS.Domain.Entites;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BAMS.Infrastructure.Repositories
{
    public class WorkingHourRepository:IWorkingHourRepository
    {
        private readonly BAMSDbContext _context;

        public WorkingHourRepository(BAMSDbContext context)
        {
            _context=context;
        }

        public async Task<List<WorkingHour>>GetAllWorkingHourAsync()
        {
            var workingHour = _context.WorkingHours.ToList();

            return workingHour;
        }

  public async Task<WorkingHour> GetWorkingHourByIdAsync(int workingHourId)
        {
            return await _context.WorkingHours.FindAsync(workingHourId);
        }

        public async Task<int> AddWorkingHourAsync(WorkingHour workingHour)
        {
            var existingEmployee = await _context.WorkingHours
                .FirstOrDefaultAsync(e => e.EmployeeId == workingHour.EmployeeId);

            if (existingEmployee != null)
            {
                throw new InvalidOperationException($"An workingHour with workingHourId {workingHour.WorkingHourId} already exists.");
            }

            _context.WorkingHours.Add(workingHour);
            await _context.SaveChangesAsync();

            return workingHour.WorkingHourId;
        }

        public async Task<bool> UpdateWorkingHourAsync(WorkingHour workingHour)
        {
            var existingWorkingHour = await _context.WorkingHours.FindAsync(workingHour.WorkingHourId);

            if (existingWorkingHour == null)
            {
                throw new InvalidOperationException($"WorknigHour with workingHourId {workingHour.WorkingHourId} does not exist.");
            }

            existingWorkingHour.EmployeeId = workingHour.EmployeeId;
            existingWorkingHour.DayOfWeek = workingHour.DayOfWeek;
            existingWorkingHour.StartDate = workingHour.StartDate;
            existingWorkingHour.EndDate=workingHour.EndDate;
            existingWorkingHour.IsAvailable=workingHour.IsAvailable;

            int rowsAffected = await _context.SaveChangesAsync();

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException($"Failed to update workingHour with workingHourId {workingHour.WorkingHourId}.");
            }
        
        return rowsAffected> 0;
        }

        public async Task<bool> DeleteWorkingHourAsync(int workingHourId)
        {
            var workingHour = await _context.WorkingHours.FindAsync(workingHourId);
            if (workingHour != null)
            {
                _context.WorkingHours.Remove(workingHour);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<WorkingHour>> GetActiveWorkingHoursAsync()
        {
            return await _context.WorkingHours
                .Where(e => e.IsAvailable == 1)
                .ToListAsync();
        }
    }
}
