using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kairo_Backend.Modules.Employees.Models;
using Kairo_Backend.Shared.Data;
using Microsoft.AspNetCore.Identity;

namespace Kairo_Backend.Shared.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedSuperAdminAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var email = configuration["SuperAdmin:Email"];
            var password = configuration["SuperAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            if (!await roleManager.RoleExistsAsync(ApplicationRoles.SuperAdmin))
            {
                await roleManager.CreateAsync(new IdentityRole(ApplicationRoles.SuperAdmin));
            }

            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser is not null)
            {
                if (!await userManager.IsInRoleAsync(existingUser, ApplicationRoles.SuperAdmin))
                {
                    await userManager.AddToRoleAsync(existingUser, ApplicationRoles.SuperAdmin);
                }

                return;
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                FirstName = "Super",
                LastName = "Admin",
                Email = email,
                Position = "Super Admin",
                HourlyRate = 1,
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.Employees.Add(employee);
            await dbContext.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                EmployeeId = employee.Id
            };

            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", createResult.Errors.Select(error => error.Description)));
            }

            await userManager.AddToRoleAsync(user, ApplicationRoles.SuperAdmin);
        }
    }
}