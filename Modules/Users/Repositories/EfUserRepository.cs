using Microsoft.EntityFrameworkCore;
using PodcastSaaS.Api.Modules.Users.Domain;
using PodcastSaaS.Api.Shared.Infra.Database;
using PodcastSaaS.Api.Shared.Infra.Filters;

namespace PodcastSaaS.Api.Modules.Users.Repositories
{
    public class EfUserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public EfUserRepository(AppDbContext db) => _db = db;

        public Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<User?> FindByLoginAsync(string login, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(x => x.Login == login, ct);

        public async Task<User> SaveAsync(User user, CancellationToken ct = default)
        {
            _db.Entry(user).State = user.Id == Guid.Empty
                ? EntityState.Added
                : EntityState.Modified;

            await _db.SaveChangesAsync(ct);
            return user;
        }


        public async Task<(IEnumerable<User> result, int total)> FindAllAsync(FilterQuery q, CancellationToken ct = default)
        {
            var baseQ = _db.Users.AsNoTracking();

            var total = await baseQ.CountAsync(ct);

            var pageQ = baseQ.ApplyOrdering(q, nameof(User.CreatedAt))
                             .ApplyPaging(q);

            var list = await pageQ.ToListAsync(ct);
            return (list, total);
        }
    }
}
