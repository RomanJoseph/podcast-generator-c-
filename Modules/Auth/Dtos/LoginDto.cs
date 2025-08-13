using System.ComponentModel.DataAnnotations;

namespace PodcastSaaS.Api.Modules.Auth.Dtos
{
    public class LoginDto
    {
        [Required, EmailAddress] public string Login { get; set; } = default!;
        [Required] public string Password { get; set; } = default!;
    }
}
