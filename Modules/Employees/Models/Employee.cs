using Kairo_Backend.Shared.Identity;

namespace Kairo_Backend.Modules.Employees.Models;

public class Employee
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? Suffix { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public ApplicationUser? User { get; set; }
}