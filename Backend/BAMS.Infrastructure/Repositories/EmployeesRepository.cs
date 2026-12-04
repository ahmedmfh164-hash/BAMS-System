using Microsoft.EntityFrameworkCore;
using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using System.Collections.Generic;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Infrastructure.Repositories
{
    public class EmployeesRepository : IEmployeesRepository
    {
        private readonly BAMSDbContext _context;

        public EmployeesRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            return await _context.Employees.Select(
                e=>new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = $"{e.People.FirstName} {e.People.LastName}",
                    Salary = e.Salary,
                    IsActive = e.IsActive
                }).ToListAsync();
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int employeeId)
        {
            return await _context.Employees
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = $"{e.People.FirstName} {e.People.LastName}",
                    Salary = e.Salary,
                    IsActive = e.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.PersonId == employee.PersonId);

            if (existingEmployee != null)
            {
                throw new InvalidOperationException($"An employee with employeeId {employee.EmployeeId} already exists.");
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return employee.EmployeeId;
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId);

            if (existingEmployee == null)
            {
                throw new InvalidOperationException($"Employee with EmployeeId {employee.EmployeeId} does not exist.");
            }

            existingEmployee.PersonId = employee.PersonId;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.IsActive = employee.IsActive;

            int rowsAffected = await _context.SaveChangesAsync();

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException($"Failed to update employee with EmployeeId {employee.EmployeeId}.");
            }
        
        return rowsAffected> 0;
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<EmployeeResponseDto>> GetEmployeesBySalaryRangeAsync(decimal minSalary, decimal maxSalary)
        {
            return await _context.Employees
                .Where(e => e.Salary >= minSalary && e.Salary <= maxSalary)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = $"{e.People.FirstName} {e.People.LastName}",
                    Salary = e.Salary,
                    IsActive = e.IsActive
                })
                .ToListAsync();

        }

        public async Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync()
        {
            return await _context.Employees
                .Where(e => e.IsActive == 1)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = $"{e.People.FirstName} {e.People.LastName}",
                    Salary = e.Salary,
                    IsActive = e.IsActive
                })
                .ToListAsync();
        }

        }
}
