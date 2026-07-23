using Kairo_Backend.Modules.Employees.Models;
using Kairo_Backend.Modules.Employees.DTOs.Requests;
using Kairo_Backend.Modules.Employees.DTOs.Responses;
using Kairo_Backend.Shared.Identity;
using Microsoft.AspNetCore.Identity;
using Kairo_Backend.Shared.Data;
using Kairo_Backend.Modules.Employees.Data.Repositories;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Kairo_Backend.Modules.Employees.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _dbContext;
    private readonly IEmployeeInvitationSenderService _invitationSender;
    private readonly IConfiguration _configuration;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        UserManager<ApplicationUser> userManager,
        AppDbContext dbContext,
        IEmployeeInvitationSenderService invitationSender,
        IConfiguration configuration
    )
    {
        _employeeRepository = employeeRepository;
        _userManager = userManager;
        _dbContext = dbContext;
        _invitationSender = invitationSender;
        _configuration = configuration;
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
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("An account with this email already exists.");
        }   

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

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmployeeId = employee.Id,
            EmailConfirmed = false
        };

        var identityResult = await _userManager.CreateAsync(user);

        if (!identityResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", identityResult.Errors.Select(error => error.Description)));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var frontendBaseUrl = _configuration["App:FrontendBaseUrl"];

        var setupLink = $"{frontendBaseUrl}/set-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(encodedToken)}";

        await transaction.CommitAsync(cancellationToken);

        await _invitationSender.SendInvitationAsync(user.Email!, setupLink);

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
