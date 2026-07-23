namespace Kairo_Backend.Modules.Employees.Services
{
    public interface IEmployeeInvitationSenderService
    {
        Task SendInvitationAsync(string email, string setupLink);
    }
}
