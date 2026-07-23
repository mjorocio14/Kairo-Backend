using System.Text;
using Kairo_Backend.Modules.Auth.DTOs.Requests;
using Kairo_Backend.Shared.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace Kairo_Backend.Modules.Auth.Services
{
    public class InvitationService : IInvitationService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public InvitationService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> CompleteInvitationAsync(
        CompleteInvitationRequest request,
        CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return InvalidInvitationResult();
            }

            string decodedToken;

            try
            {
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
            }
            catch (FormatException)
            {
                return InvalidInvitationResult();
            }

            cancellationToken.ThrowIfCancellationRequested();

            var resetResult = await _userManager.ResetPasswordAsync(
                user,
                decodedToken,
                request.NewPassword);

            if (!resetResult.Succeeded)
            {
                return resetResult;
            }

            user.EmailConfirmed = true;

            return await _userManager.UpdateAsync(user);
        }

        private static IdentityResult InvalidInvitationResult()
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidInvitation",
                Description = "Invalid invitation."
            });
        }
    }
}