using Microsoft.AspNetCore.Http;

namespace PodcastSaaS.Api.Shared.Infra.Filters
{
    public static class FilterParser
    {
        public static FilterQuery Parse(IQueryCollection q, bool disablePagination = false)
        {
            string[] split(string? s) => string.IsNullOrWhiteSpace(s) ? [] : s.Split(',').Select(x => x.Trim()).ToArray();

            return new FilterQuery
            {
                Page = disablePagination ? null : TryInt(q["page"], 1),
                PerPage = disablePagination ? null : TryInt(q["per_page"], 10),
                OrderBy = q["orderBy"],
                OrderType = string.IsNullOrEmpty(q["orderType"]) ? null : q["orderType"].ToString().ToUpperInvariant(),
                FilterBy = split(q["filterBy"]),
                FilterType = split(q["filterType"]),
                FilterValue = split(q["filterValue"]),
            };
        }

        private static int TryInt(string? v, int def) => int.TryParse(v, out var n) ? n : def;
    }
}
