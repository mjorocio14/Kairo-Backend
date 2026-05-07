using System.ComponentModel.DataAnnotations;

namespace Kairo.Api.Modules.Employees.Models;

public class CreateEmployeeRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public string Position { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal HourlyRate { get; set; }
}