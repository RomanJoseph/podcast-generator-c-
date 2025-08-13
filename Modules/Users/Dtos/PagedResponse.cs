namespace PodcastSaaS.Api.Modules.Users.Dtos
{
    public class PagedResponse<T>
    {
        public required IEnumerable<T> Result { get; init; }
        public int Total { get; init; }
        public int Total_Page { get; init; }
    }
}
