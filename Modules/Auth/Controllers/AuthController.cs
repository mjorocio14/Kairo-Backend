using Kairo_Backend.Modules.Auth.DTOs.Requests;
using Kairo_Backend.Modules.Auth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo_Backend.Modules.Auth.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly IInvitationService _invitationService;

        public AuthController(IInvitationService invitationService)
        {
            _invitationService = invitationService;
        }

        [AllowAnonymous]
        [HttpPost("complete-invitation")]
        public async Task<IActionResult> CompleteInvitation(
        CompleteInvitationRequest request,
        CancellationToken cancellationToken
        )
        {
            var result = await _invitationService.CompleteInvitationAsync(request, cancellationToken);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok();
        }
    }
}