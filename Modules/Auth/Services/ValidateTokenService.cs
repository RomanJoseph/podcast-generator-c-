using PodcastSaaS.Api.Modules.Auth.Infra.Jwt;
using PodcastSaaS.Api.Modules.Users.Repositories;

namespace PodcastSaaS.Api.Modules.Auth.Services
{
    public class ValidateTokenService
    {
        private readonly JwtService _jwt;
        private readonly IUserRepository _users;

        public ValidateTokenService(JwtService jwt, IUserRepository users)
        {
            _jwt = jwt;
            _users = users;
        }

        public async Task<object> Execute(string token, CancellationToken ct = default)
        {
            var principal = _jwt.Validate(token);
            if (principal is null) return new { isTokenValid = false };

            var idStr = principal.FindFirst("id")?.Value ?? principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(idStr, out var id)) return new { isTokenValid = false };

            var user = await _users.FindByIdAsync(id, ct);
            return new { isTokenValid = user is not null };
        }
    }
}
