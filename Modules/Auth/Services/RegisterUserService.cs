using PodcastSaaS.Api.Modules.Auth.Dtos;
using PodcastSaaS.Api.Modules.Users.Domain;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Shared.Infra.Hash;

namespace PodcastSaaS.Api.Modules.Auth.Services
{
    public class RegisterUserService
    {
        private readonly IUserRepository _users;
        private readonly HashService _hash;

        public RegisterUserService(IUserRepository users, HashService hash)
        {
            _users = users;
            _hash = hash;
        }

        public async Task<User> Execute(RegisterDto data, CancellationToken ct = default)
        {
            var exists = await _users.FindByLoginAsync(data.Login, ct);
            if (exists is not null)
                throw new InvalidOperationException("Já existe um usuário com esse login!");

            var user = new User
            {
                Login = data.Login,
                Password = _hash.HashPassword(data.Password),
                Name = data.Name,
                Role = UserRole.customer
            };
            return await _users.SaveAsync(user, ct);
        }
    }
}
