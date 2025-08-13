using PodcastSaaS.Api.Modules.Users.Domain;
using PodcastSaaS.Api.Modules.Users.Dtos;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Shared.Infra.Hash;

namespace PodcastSaaS.Api.Modules.Users.Services
{
    public class UpdateUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly HashService _hashService;

        public UpdateUserService(IUserRepository userRepository, HashService hashService)
        {
            _userRepository = userRepository;
            _hashService = hashService;
        }

        public async Task<User> Execute(Guid id, UpdateUserRequest data, CancellationToken ct = default)
        {
            var user = await _userRepository.FindByIdAsync(id, ct);
            if (user is null) throw new InvalidOperationException("Usuário não encontrado!");

            if (!string.IsNullOrWhiteSpace(data.Login)) user.Login = data.Login;
            if (!string.IsNullOrWhiteSpace(data.Name)) user.Name = data.Name;
            if (data.Role.HasValue) user.Role = data.Role.Value;

            if (!string.IsNullOrWhiteSpace(data.Password))
            {
                user.Password = _hashService.HashPassword(data.Password);
            }

            user.UpdatedAt = DateTime.UtcNow;

            var saved = await _userRepository.SaveAsync(user, ct);

            return saved;
        }
    }
}
