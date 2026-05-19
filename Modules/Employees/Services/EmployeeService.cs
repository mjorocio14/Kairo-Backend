using Kairo.Api.Modules.Employees.Data;
using Kairo.Api.Modules.Employees.Models;
using Kairo.Api.Modules.Employees.DTOs.Requests;
using Kairo.Api.Modules.Employees.DTOs.Responses;

namespace Kairo.Api.Modules.Employees.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        return employees.Select(employee => new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            LastName = employee.LastName,
            Suffix = employee.Suffix,
            Email = employee.Email,
            Position = employee.Position,
            HourlyRate = employee.HourlyRate
        }).ToList();
    }

    public async Task<EmployeeResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

        if (employee is null)
        {
            return null;
        }

        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            LastName = employee.LastName,
            Suffix = employee.Suffix,
            Email = employee.Email,
            Position = employee.Position,
            HourlyRate = employee.HourlyRate
        };
    }

    public async Task<EmployeeResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            LastName = request.LastName,
            Suffix = request.Suffix,
            Email = request.Email,
            Position = request.Position,
            HourlyRate = request.HourlyRate,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _employeeRepository.SaveChangesAsync(cancellationToken);

        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            LastName = request.LastName,
            Suffix = request.Suffix,
            Email = request.Email,
            Position = request.Position,
            HourlyRate = request.HourlyRate,
        };
    }

    public async Task<EmployeeResponse?> UpdateAsync(
        Guid id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);

        if (employee is null)
        {
            return null;
        }

        employee.FirstName = request.FirstName;
        employee.MiddleName = request.MiddleName;
        employee.LastName = request.LastName;
        employee.Suffix = request.Suffix;
        employee.Email = request.Email;
        employee.Position = request.Position;
        employee.HourlyRate = request.HourlyRate;

        await _employeeRepository.Update(employee, cancellationToken);
        await _employeeRepository.SaveChangesAsync(cancellationToken);

        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            LastName = employee.LastName,
            Suffix = employee.Suffix,
            Email = employee.Email,
            Position = employee.Position,
            HourlyRate = employee.HourlyRate,
        };
    }
}
