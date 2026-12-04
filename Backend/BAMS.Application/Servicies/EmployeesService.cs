using BAMS.Domain.Entites;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.DTOs.Requests.Employees;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Mappers;
namespace BAMS.Application.Services
{
    public class EmployeesService : IEmployeesService
    {
        private readonly IEmployeesRepository _employeesRepository;

        public EmployeesService(IEmployeesRepository employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }

        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            return await _employeesRepository.GetAllEmployeesAsync();
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int employeeId)
        {
            return await _employeesRepository.GetEmployeeByIdAsync(employeeId);
        }


        public async Task<int> AddEmployeeAsync(CreateEmployeeRequestDto dto)
        {
            try { 
             var employee = dto.ToEntity();
             employee.EmployeeId = await _employeesRepository.AddEmployeeAsync(employee);
             return employee.EmployeeId;
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

        }

        public async Task<bool> UpdateEmployeeAsync(UpdateEmployeeRequestDto dto)
        {
            try
            {
                var employee = dto.ToEntity();
               return await _employeesRepository.UpdateEmployeeAsync(employee);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            return await _employeesRepository.DeleteEmployeeAsync(employeeId);
        }

        public async Task<List<EmployeeResponseDto>> GetEmployeesBySalaryRangeAsync(decimal minSalary, decimal maxSalary)
        {
            return await _employeesRepository.GetEmployeesBySalaryRangeAsync(minSalary, maxSalary) ;
        }

        public async Task<List<EmployeeResponseDto>> GetActiveEmployeesAsync()
        {
            return  await _employeesRepository.GetActiveEmployeesAsync();
        }

    }
}
