using BAMS.Domain.Entites;
using BAMS.Application.DTOs.Requests.Employees;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Application.Mappers
{
    public static class EmployeeMapping
    {
        public static Employee ToEntity(this CreateEmployeeRequestDto requestDto)
        {
            return new Employee
            {
                PersonId = requestDto.PersonId,
                Salary = requestDto.Salary,
                IsActive = requestDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Employee ToEntity(this UpdateEmployeeRequestDto requestDto)
        {
            return new Employee
            {
                EmployeeId = requestDto.EmployeeId,
                Salary = requestDto.Salary,
                IsActive = requestDto.IsActive
            };
        }

   

    }
}
