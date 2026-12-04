using BAMS.Application.DTOs.Requests.Appointments;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;


namespace BAMS.Application.Mappers
{
    public static class AppointmentMapping
    {
         public static Appointment ToEntity(this CreateAppointmentRequestDto requestDto)
        {
            return new Appointment
            {
                EmployeeId = requestDto.EmployeeId,
                CustomerId = requestDto.CustomerId,
                ServiceId = requestDto.ServiceId,
                StartDate=DateTime.Now,
                EndDate=requestDto.EndDate,
                Status=requestDto.Status,
                Notes=requestDto.Notes
            };
        }

        public static Appointment ToEntity(this UpdateAppointmentRequestDto requestDto)
        {
            return new Appointment
            {
                AppointmentId=requestDto.AppointmentId,
               EmployeeId = requestDto.EmployeeId,
                CustomerId = requestDto.CustomerId,
                ServiceId = requestDto.ServiceId,
                StartDate=DateTime.Now,
                EndDate=requestDto.EndDate,
                Status=requestDto.Status,
                Notes=requestDto.Notes
            };
        }

     

    }

    
}
