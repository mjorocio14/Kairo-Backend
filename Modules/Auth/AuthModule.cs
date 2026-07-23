using Kairo_Backend.Modules.Auth.Services;

namespace Kairo_Backend.Modules.Auth
{
    public static class AuthModule
    {
        public static IServiceCollection AddAuthModule(this IServiceCollection services)
        {
            services.AddScoped<IInvitationService, InvitationService>();
            return services;
        }
    }
}