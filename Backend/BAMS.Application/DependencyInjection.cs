using Microsoft.Extensions.DependencyInjection;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.Services;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Servicies;
using BAMS.Application.Servicies;

namespace BAMS.Application
{
   public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IPeopleService, PeopleService>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<IRolesService, RolesService>();
            services.AddScoped<IServicesService, ServicesService>();
            services.AddScoped<IEmployeesService, EmployeesService>();
            services.AddScoped<ICustomersService, CustomersService>();
            services.AddScoped<IWorkingHourService, WorkingHourService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IRolePermissionService, RolePermissionService>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }

    }
}
