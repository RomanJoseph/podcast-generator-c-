using BCrypt.Net;

namespace PodcastSaaS.Api.Shared.Infra.Hash
{
    public class HashService
    {
        public string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);
        public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
