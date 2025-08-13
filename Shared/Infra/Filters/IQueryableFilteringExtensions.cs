using System.Linq.Expressions;

namespace PodcastSaaS.Api.Shared.Infra.Filters
{
    public static class IQueryableFilteringExtensions
    {
        public static IQueryable<T> ApplyOrdering<T>(this IQueryable<T> q, FilterQuery f, string defaultOrderBy = "CreatedAt")
        {
            var prop = string.IsNullOrWhiteSpace(f.OrderBy) ? defaultOrderBy : f.OrderBy;
            var param = Expression.Parameter(typeof(T), "x");
            var member = Expression.PropertyOrField(param, prop);
            var keySelector = Expression.Lambda(member, param);

            var method = (f.OrderType ?? "DESC") == "DESC" ? "OrderByDescending" : "OrderBy";
            var call = Expression.Call(typeof(Queryable), method, new[] { typeof(T), member.Type }, q.Expression, Expression.Quote(keySelector));
            return q.Provider.CreateQuery<T>(call);
        }

        public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> q, FilterQuery f)
        {
            if (f.PerPage is null || f.Page is null) return q;
            return q.Skip((f.Page.Value - 1) * f.PerPage.Value).Take(f.PerPage.Value);
        }
    }
}
