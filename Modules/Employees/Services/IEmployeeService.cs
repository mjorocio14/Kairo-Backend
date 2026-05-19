using Kairo.Api.Modules.Employees.DTOs.Requests;
using Kairo.Api.Modules.Employees.DTOs.Responses;

namespace Kairo.Api.Modules.Employees.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<EmployeeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<EmployeeResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken);
    Task<EmployeeResponse?> UpdateAsync(
        Guid id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken);
}
