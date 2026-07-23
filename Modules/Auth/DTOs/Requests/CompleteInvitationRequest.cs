using System.ComponentModel.DataAnnotations;

namespace Kairo_Backend.Modules.Auth.DTOs.Requests
{
    public class CompleteInvitationRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}