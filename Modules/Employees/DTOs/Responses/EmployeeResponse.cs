namespace Kairo.Api.Modules.Employees.Models;

public class CreateEmployeeResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? Suffix { get; set; }
    public string Position { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
}