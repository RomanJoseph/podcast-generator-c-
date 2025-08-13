namespace PodcastSaaS.Api.Shared.Infra.Filters
{
    public class FilterQuery
    {
        public int? Page { get; set; }
        public int? PerPage { get; set; }
        public string? OrderBy { get; set; }
        public string? OrderType { get; set; } // ASC | DESC
        public string[] FilterBy { get; set; } = [];
        public string[] FilterType { get; set; } = [];
        public string[] FilterValue { get; set; } = [];
    }
}
