using System.Security.Claims;

namespace PodcastSaaS.Api.Shared.Infra.Http
{
    public static class CurrentUserAccessor
    {
        public static string? GetUserId(this ClaimsPrincipal user)
            => user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("id");
    }
}
