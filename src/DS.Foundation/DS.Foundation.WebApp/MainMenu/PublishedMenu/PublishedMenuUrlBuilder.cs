namespace DS.Foundation.WebApp.MainMenu.PublishedMenu
{
    /// <summary>
    /// Builds navigation URLs from published menu node base URL and segment.
    /// </summary>
    public static class PublishedMenuUrlBuilder
    {
        /// <param name="baseUrl">Item base URL; empty = same site.</param>
        /// <param name="segment">Click segment; empty = no link; <c>/</c> = root.</param>
        /// <param name="requestAuthority">Host and port of the current request; <c>null</c> when unavailable.</param>
        public static string BuildUrl(string? baseUrl, string? segment, string? requestAuthority)
        {
            if (string.IsNullOrEmpty(segment))
            {
                return string.Empty;
            }

            if (string.IsNullOrWhiteSpace(baseUrl) || IsSameAuthority(baseUrl, requestAuthority))
            {
                return segment == "/" ? "/" : "/" + segment;
            }

            return segment == "/" ? baseUrl : baseUrl + "/" + segment;
        }

        /// <summary>
        /// Compares host and port of <paramref name="baseUrl"/> with the request authority, ignoring scheme and case.
        /// </summary>
        public static bool IsSameAuthority(string baseUrl, string? requestAuthority)
        {
            if (string.IsNullOrWhiteSpace(requestAuthority) ||
                !Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out var uri))
            {
                return true;
            }

            var (host, port) = SplitAuthority(requestAuthority);
            if (!string.Equals(uri.Host, host, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return port == null || uri.Port == port;
        }

        private static (string Host, int? Port) SplitAuthority(string authority)
        {
            var value = authority.Trim();

            if (value.StartsWith('['))
            {
                var end = value.IndexOf(']');
                if (end > 0)
                {
                    var host = value[..(end + 1)];
                    var rest = value[(end + 1)..];
                    return (host, rest.StartsWith(':') && int.TryParse(rest[1..], out var ipv6Port) ? ipv6Port : null);
                }
            }

            var colon = value.LastIndexOf(':');
            if (colon > 0 && int.TryParse(value[(colon + 1)..], out var port))
            {
                return (value[..colon], port);
            }

            return (value, null);
        }
    }
}