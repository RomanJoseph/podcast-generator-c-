using PodcastSaaS.Api.Modules.Auth.Dtos;
using PodcastSaaS.Api.Modules.Auth.Infra.Jwt;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Shared.Infra.Hash;

namespace PodcastSaaS.Api.Modules.Auth.Services
{
    public class AuthenticateUserService
    {
        private readonly IUserRepository _users;
        private readonly HashService _hash;
        private readonly JwtService _jwt;

        public AuthenticateUserService(IUserRepository users, HashService hash, JwtService jwt)
        {
            _users = users;
            _hash = hash;
            _jwt = jwt;
        }

        public async Task<(object user, string token)> Execute(LoginDto data, CancellationToken ct = default)
        {
            var user = await _users.FindByLoginAsync(data.Login, ct);
            if (user is null) throw new UnauthorizedAccessException("Usuário ou senha incorretos!");

            if (!_hash.Verify(data.Password, user.Password))
                throw new UnauthorizedAccessException("Usuário ou senha incorretos!");

            var token = _jwt.GenerateToken(user.Id.ToString());

            // instanceToInstance do Nest -> aqui você pode omitir o Password
            var safeUser = new { user.Id, user.Login, user.Name, user.Role, user.CreatedAt, user.UpdatedAt };
            return (safeUser, token);
        }
    }
}
