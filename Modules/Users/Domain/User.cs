using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PodcastSaaS.Api.Modules.Users.Domain
{
    [Table("users")]
    public class User
    {
        [Key]
        public Guid Id { get; set; } = default!;

        [MaxLength(255)]
        public string Login { get; set; } = default!;

        [MaxLength(255)]
        public string Password { get; set; } = default!;

        [MaxLength(255)]
        public string Name { get; set; } = default!;

        public UserRole Role { get; set; } = UserRole.customer;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
