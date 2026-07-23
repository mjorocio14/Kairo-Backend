using Kairo_Backend.Modules.Auth.DTOs.Requests;
using Microsoft.AspNetCore.Identity;

namespace Kairo_Backend.Modules.Auth.Services
{
    public interface IInvitationService
    {
        Task<IdentityResult> CompleteInvitationAsync(CompleteInvitationRequest request, CancellationToken cancellationToken);
    }
}