using Kairo_Backend.Modules.Employees.Models;
using Microsoft.AspNetCore.Identity;

namespace Kairo_Backend.Shared.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
    }
}