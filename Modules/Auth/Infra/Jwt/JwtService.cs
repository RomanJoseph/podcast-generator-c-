using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PodcastSaaS.Api.Modules.Auth.Infra.Jwt
{
    public class JwtService
    {
        private readonly JwtOptions _opts;
        private readonly SymmetricSecurityKey _key;

        public JwtService(IOptions<JwtOptions> options)
        {
            _opts = options.Value;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.Secret));
        }

        public string GenerateToken(string userId)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim("id", userId)
            };

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_opts.ExpiresInMinutes),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public ClaimsPrincipal? Validate(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var valParams = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _key
            };
            try
            {
                var principal = handler.ValidateToken(token, valParams, out _);
                return principal;
            }
            catch { return null; }
        }
    }
}
