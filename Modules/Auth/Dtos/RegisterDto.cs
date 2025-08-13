using System.ComponentModel.DataAnnotations;
using PodcastSaaS.Api.Modules.Users.Domain;

namespace PodcastSaaS.Api.Modules.Auth.Dtos
{
    public class RegisterDto
    {
        [Required, EmailAddress] public string Login { get; set; } = default!;
        [Required] public string Password { get; set; } = default!;
        [Required] public string Name { get; set; } = default!;
        [Required] public UserRole Role { get; set; }
    }
}
