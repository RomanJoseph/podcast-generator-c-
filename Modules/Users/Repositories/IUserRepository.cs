using PodcastSaaS.Api.Modules.Users.Domain;
using PodcastSaaS.Api.Shared.Infra.Filters;

namespace PodcastSaaS.Api.Modules.Users.Repositories
{
    public interface IUserRepository
    {
        Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default);
        Task<User?> FindByLoginAsync(string login, CancellationToken ct = default);
        Task<User> SaveAsync(User user, CancellationToken ct = default);
        Task<(IEnumerable<User> result, int total)> FindAllAsync(FilterQuery query, CancellationToken ct = default);
    }
}
