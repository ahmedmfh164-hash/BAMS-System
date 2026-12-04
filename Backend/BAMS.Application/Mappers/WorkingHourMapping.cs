using BAMS.Application.DTOs.Requests.WorkingHours;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Mappers
{
    public static class WorkingHourMapping
    {
   public static WorkingHour ToEntity(this CreateWorkingHourRequestDto requestDto)
        {
            return new WorkingHour
            {
               EmployeeId=requestDto.EmployeeId,
               DayOfWeek=requestDto.DayOfWeek,
               StartDate=requestDto.StartDate,
               EndDate=requestDto.EndDate,
               IsAvailable=requestDto.IsAvailable
            };
        }

        public static WorkingHour ToEntity(this UpdateWorkingHourRequestDto requestDto)
        {
            return new WorkingHour
            {
                WorkingHourId=requestDto.WorkingHourId,
                EmployeeId=requestDto.EmployeeId,
               DayOfWeek=requestDto.DayOfWeek,
               StartDate=requestDto.StartDate,
               EndDate=requestDto.EndDate,
               IsAvailable=requestDto.IsAvailable
            };
        }

        public static WorkingHourResponseDto ToResponseDto(this WorkingHour workingHour)
        {
            return new WorkingHourResponseDto
            {
                WorkingHourId=workingHour.WorkingHourId,
                EmployeeId=workingHour.EmployeeId,
               DayOfWeek=workingHour.DayOfWeek,
               StartDate=workingHour.StartDate,
               EndDate=workingHour.EndDate,
               IsAvailable=workingHour.IsAvailable
            };
        }
    }
}
