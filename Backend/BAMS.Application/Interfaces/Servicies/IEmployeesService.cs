using BAMS.Application.DTOs.Responses;
using BAMS.Application.DTOs.Requests.Employees;

namespace BAMS.Application.Interfaces.Services
{
    public interface IEmployeesService
    {
        public Task<EmployeeResponseDto> GetEmployeeByIdAsync(int employeeId);
        public Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
        public Task<int> AddEmployeeAsync(CreateEmployeeRequestDto createEmployeeRequestDto);
        public Task<bool> UpdateEmployeeAsync(UpdateEmployeeRequestDto updateEmployeeRequestDto);
        public Task<bool> DeleteEmployeeAsync(int employeeId);
        public Task<List<EmployeeResponseDto>> GetEmployeesBySalaryRangeAsync(decimal minSalary, decimal maxSalary);
        public Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync();
    }
}
