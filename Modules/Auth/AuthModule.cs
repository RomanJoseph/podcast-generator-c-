using Microsoft.Extensions.DependencyInjection;
using PodcastSaaS.Api.Modules.Auth.Infra.Jwt;
using PodcastSaaS.Api.Modules.Auth.Services;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Shared.Infra.Hash;

namespace PodcastSaaS.Api.Modules.Auth
{
    public static class AuthModule
    {
        public static IServiceCollection AddAuthModule(this IServiceCollection services)
        {
            services.AddSingleton<JwtService>();

            services.AddScoped<RegisterUserService>();
            services.AddScoped<AuthenticateUserService>();
            services.AddScoped<ValidateTokenService>();

            services.AddScoped<HashService>();

            services.AddScoped<IUserRepository, EfUserRepository>();

            return services;
        }
    }
}
