using BAMS.Application.DTOs.Requests.Appointments;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Domain.Entites;
using BAMS.Application.Mappers;

namespace BAMS.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<List<AppointmentResponseDto>> GetAllAppointmentsAsync()
        {
            return await _appointmentRepository.GetAllAppointmentsAsync();
        }

        public async Task<AppointmentResponseDto?> GetAppointmentByIdAsync(int appointmentId)
        {
            return await _appointmentRepository.GetAppointmentByIdAsync(appointmentId);
        }

        public async Task<List<AppointmentResponseDto>> GetAppointmentByEmployeeIdAsync(int employeeId)
        {
            return  await _appointmentRepository.GetAppointmentByEmployeeIdAsync(employeeId);
        }

        public async Task<List<AppointmentResponseDto>> GetAppointmentByCustomerIdAsync(int customerId)
        {
            return  await _appointmentRepository.GetAppointmentByCustomerIdAsync(customerId) ;
        }

        public async Task<List<AppointmentResponseDto>> GetAppointmentByServiceIdAsync(int serviceId)
        {
            return  await _appointmentRepository.GetAppointmentByServiceIdAsync(serviceId);
        }

        public async Task<int> AddAppointmentAsync(CreateAppointmentRequestDto dto)
        {
            try
            {
                var appointment = dto.ToEntity();
                appointment.AppointmentId = await _appointmentRepository.AddAppointmentAsync(appointment);
                return appointment.AppointmentId;
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

        }

        public async Task<bool> UpdateAppointmentAsync(UpdateAppointmentRequestDto dto)
        {
            try
            {
                var appointment = dto.ToEntity();
                return await _appointmentRepository.UpdateAppointmentAsync(appointment);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public async Task<bool> DeleteAppointmentAsync(int appointmentId)
        {
            return await _appointmentRepository.DeleteAppointmentAsync(appointmentId);
        }

        public async Task<List<AppointmentResponseDto>> GetAppointmentsByStatusAsync(string status)
        {
            return await _appointmentRepository.GetAppointmentsByStatusAsync(status) ;
        }


    }
}
