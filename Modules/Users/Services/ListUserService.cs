using PodcastSaaS.Api.Modules.Users.Domain;
using PodcastSaaS.Api.Modules.Users.Dtos;
using PodcastSaaS.Api.Modules.Users.Repositories;
using PodcastSaaS.Api.Shared.Infra.Filters;

namespace PodcastSaaS.Api.Modules.Users.Services
{
    public class ListUserService
    {
        private readonly IUserRepository _repo;
        public ListUserService(IUserRepository repo) => _repo = repo;

        public async Task<PagedResponse<User>> Execute(FilterQuery query, CancellationToken ct = default)
        {
            var (result, total) = await _repo.FindAllAsync(query, ct);
            var per = query.PerPage ?? 10;
            return new PagedResponse<User>
            {
                Result = result,
                Total = total,
                Total_Page = (int)Math.Ceiling(total / (double)per)
            };
        }
    }
}
