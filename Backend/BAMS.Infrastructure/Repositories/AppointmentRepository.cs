using BAMS.Domain.Entites;
using BAMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Infrastructure.Repositories
{
    public class AppointmentRepository:IAppointmentRepository
    {
         private readonly BAMSDbContext _context;

        public AppointmentRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<AppointmentResponseDto>> GetAllAppointmentsAsync()
        {
            var appointments= await _context.Appointments.AsNoTracking().Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).ToListAsync();

            return appointments;
        }

        public async Task<AppointmentResponseDto?> GetAppointmentByIdAsync(int appointmentId)
        {
            return  await _context.Appointments.AsNoTracking().Where(a=>a.AppointmentId==appointmentId).Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).FirstOrDefaultAsync();
        }

         public async Task<List<AppointmentResponseDto>> GetAppointmentByEmployeeIdAsync(int employeeId)
        {
            var appointments= await _context.Appointments.AsNoTracking().Where(a=>a.EmployeeId==employeeId).Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).ToListAsync();

            return appointments;
        }

         public async Task<List<AppointmentResponseDto>> GetAppointmentByCustomerIdAsync(int customerId)
        {
            var appointments= await _context.Appointments.AsNoTracking().Where(e=>e.CustomerId==customerId).Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).ToListAsync();

            return appointments;
        }

        public async Task<List<AppointmentResponseDto>> GetAppointmentByServiceIdAsync(int serviceId)
        {
            var appointments = await _context.Appointments.AsNoTracking().Where(e => e.EmployeeId==serviceId).Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).ToListAsync();

            return appointments;
        }

        public async Task<int> AddAppointmentAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment.AppointmentId;
        }

        public async Task<bool> UpdateAppointmentAsync(Appointment appointment)
        {
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(e => e.AppointmentId == appointment.AppointmentId);

            if (existingAppointment == null)
            {
                throw new InvalidOperationException($"Appointment with appointmentId {appointment.AppointmentId} does not exist.");
            }

            existingAppointment.CustomerId = appointment.CustomerId;
            existingAppointment.EmployeeId = appointment.EmployeeId;
            existingAppointment.ServiceId = appointment.ServiceId;
            existingAppointment.EndDate=appointment.EndDate;
            existingAppointment.Status=appointment.Status;
            existingAppointment.Notes=appointment.Notes;

            int rowsAffected = await _context.SaveChangesAsync();

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException($"Failed to update appointment with AppointmentId {appointment.AppointmentId}.");
            }
        
        return rowsAffected> 0;
        }

        public async Task<bool> DeleteAppointmentAsync(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }


        public async Task<List<AppointmentResponseDto>> GetAppointmentsByStatusAsync(string status)
        {
            return await _context.Appointments.AsNoTracking()
                .Where(e => e.Status == status).Select(
                a=>new AppointmentResponseDto
            {
                AppointmentId=a.AppointmentId,
                EmployeeName = $"{a.Employee.People.FirstName} {a.Employee.People.LastName}",
                CustomerName = $"{a.Customer.People.FirstName} {a.Customer.People.LastName}",
                ServiceName = a.Service.ServiceName,
                StartDate=a.StartDate,
                EndDate=a.EndDate,
                Status=a.Status,
                Notes=a.Notes
            }).ToListAsync();
        }


    }
}
