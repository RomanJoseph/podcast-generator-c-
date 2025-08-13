using System.ComponentModel.DataAnnotations;
using PodcastSaaS.Api.Modules.Users.Domain;

namespace PodcastSaaS.Api.Modules.Users.Dtos
{
    public class UpdateUserRequest
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public UserRole? Role { get; set; }

        public CustomerData? Customer_Data { get; set; } // placeholder para espelhar sua estrutura

        public class CustomerData
        {
            [Required] public string Phone { get; set; } = default!;
            [Required] public string Document { get; set; } = default!;
            [Required] public string Condominium_Id { get; set; } = default!;
        }
    }
}
