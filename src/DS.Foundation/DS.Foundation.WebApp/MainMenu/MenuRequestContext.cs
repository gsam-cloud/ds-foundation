using Microsoft.AspNetCore.Http;

namespace DS.Foundation.WebApp.MainMenu
{
    /// <summary>
    /// Request-scoped data passed to every <see cref="Services.IMenuDataSource"/> when building menu items.
    /// </summary>
    public sealed class MenuRequestContext
    {
        public required string Route { get; init; }

        public required IReadOnlyList<string> UserRoles { get; init; }

        /// <summary>
        /// Host and optional port of the incoming request (for example from <see cref="HttpRequest.Host"/> or
        /// <c>X-Forwarded-Host</c>). Used to resolve same-site vs cross-application menu URLs.
        /// </summary>
        public string? RequestAuthority { get; init; }

        public CancellationToken CancellationToken { get; init; }

        /// <summary>
        /// Resolves the caller authority, preferring the first value of <c>X-Forwarded-Host</c> when present.
        /// </summary>
        public static string? ResolveRequestAuthority(HttpRequest request)
        {
            var forwarded = request.Headers["X-Forwarded-Host"].FirstOrDefault()?.Split(',')[0].Trim();
            return string.IsNullOrEmpty(forwarded) ? request.Host.Value : forwarded;
        }
    }
}