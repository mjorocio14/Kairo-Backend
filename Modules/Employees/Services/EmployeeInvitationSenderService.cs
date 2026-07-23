using Kairo_Backend.Shared.Email;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Kairo_Backend.Modules.Employees.Services
{
    public class EmployeeInvitationSenderService : IEmployeeInvitationSenderService
    {
        private readonly EmailOptions _emailOptions;
        private readonly ILogger<EmployeeInvitationSenderService> _logger;

        public EmployeeInvitationSenderService(
            IOptions<EmailOptions> emailOptions,
            ILogger<EmployeeInvitationSenderService> logger)
        {
            _emailOptions = emailOptions.Value;
            _logger = logger;
        }

        public async Task SendInvitationAsync(string email, string setupLink)
        {
            if (string.IsNullOrWhiteSpace(_emailOptions.SendGridApiKey))
            {
                throw new InvalidOperationException("SendGrid API key is not configured.");
            }

            if (string.IsNullOrWhiteSpace(_emailOptions.FromEmail))
            {
                throw new InvalidOperationException("Invitation sender email is not configured.");
            }

            var client = new SendGridClient(_emailOptions.SendGridApiKey);
            var from = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName);
            var to = new EmailAddress(email);
            const string subject = "Set up your Kairo account";

            var plainTextContent = $"""
                Welcome to Kairo the employee time management platform of Drive Health Solutions, LLC.

                Click this link to set your password:
                {setupLink}

                If you were not expecting this invitation, you can ignore this email.
                """;

            var htmlContent = $"""
                <p>Welcome to Kairo the employee time management platform of Drive Health Solutions, LLC.</p>
                <p>Click this link to set your password:</p>
                <p><a href="{setupLink}">Set your password</a></p>
                <p>If you were not expecting this invitation, you can ignore this email.</p>
                """;

            var message = MailHelper.CreateSingleEmail(
                from,
                to,
                subject,
                plainTextContent,
                htmlContent);

            var response = await client.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Employee invitation email queued for {Email}.", email);
                return;
            }

            var responseBody = await response.Body.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Failed to send employee invitation email. SendGrid returned {(int)response.StatusCode}: {responseBody}");
        }
    }
}
