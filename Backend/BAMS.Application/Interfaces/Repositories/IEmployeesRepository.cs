using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IEmployeesRepository
    {
        public Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
        public Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int employeeId);
        public Task<int> AddEmployeeAsync(Employee employee);
        public Task<bool> UpdateEmployeeAsync(Employee employee);
        public Task<bool> DeleteEmployeeAsync(int employeeId);
        public Task<List<EmployeeResponseDto>> GetEmployeesBySalaryRangeAsync(decimal minSalary, decimal maxSalary);
        public Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync();

    }
}
