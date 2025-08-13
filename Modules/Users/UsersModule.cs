using Microsoft.Extensions.DependencyInjection;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Modules.Users.Services;
using PodcastSaaS.Api.Shared.Infra.Hash;

namespace PodcastSaaS.Api.Modules.Users
{
    public static class UsersModule
    {
        public static IServiceCollection AddUsersModule(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, EfUserRepository>();
            services.AddScoped<ListUserService>();
            services.AddScoped<UpdateUserService>();

            services.AddScoped<HashService>();
            return services;
        }
    }
}
