namespace Kairo_Backend.Shared.Email
{
    public class EmailOptions
    {
        public string SendGridApiKey { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "Drive Health Solutions, LLC";
    }
}
