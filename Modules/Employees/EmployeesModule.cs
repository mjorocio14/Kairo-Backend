using Kairo_Backend.Modules.Employees.Data.Repositories;
using Kairo_Backend.Modules.Employees.Services;

namespace Kairo_Backend.Modules.Employees;

public static class EmployeesModule
{
    public static IServiceCollection AddEmployeesModule(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IEmployeeInvitationSenderService, EmployeeInvitationSenderService>();

        return services;
    }
}
