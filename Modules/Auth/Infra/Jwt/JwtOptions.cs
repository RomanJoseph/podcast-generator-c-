namespace PodcastSaaS.Api.Modules.Auth.Infra.Jwt
{
    public class JwtOptions
    {
        public string Secret { get; set; } = "default_secret";
        public int ExpiresInMinutes { get; set; } = 60 * 24; // 1 dia
    }
}
