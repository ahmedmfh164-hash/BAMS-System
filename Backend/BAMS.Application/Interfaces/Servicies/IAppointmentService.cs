using BAMS.Application.DTOs.Requests.Appointments;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Interfaces.Services
{
    public interface IAppointmentService
    {
        public Task<List<AppointmentResponseDto>> GetAllAppointmentsAsync();
        public Task<AppointmentResponseDto> GetAppointmentByIdAsync(int appointmentId);
        public Task<List<AppointmentResponseDto>> GetAppointmentByEmployeeIdAsync(int employeeId);
        public Task<List<AppointmentResponseDto>> GetAppointmentByCustomerIdAsync(int customerId);
        public Task<List<AppointmentResponseDto>> GetAppointmentByServiceIdAsync(int serviceId);
        public Task<int> AddAppointmentAsync(CreateAppointmentRequestDto dto);
        public Task<bool> UpdateAppointmentAsync(UpdateAppointmentRequestDto dto);
        public Task<bool> DeleteAppointmentAsync(int appointmentId);
        public Task<List<AppointmentResponseDto>> GetAppointmentsByStatusAsync(string status);


    }
}
