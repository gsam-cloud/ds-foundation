using System.Security.Cryptography;
using System.Text;
using DS.Foundation.WebApp.MainMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.Services
{
    public abstract class MenuDataSourceBase : IMenuDataSource
    {
        public Task<IList<Menu>> GetMenuItemsAsync(
            string route,
            IReadOnlyCollection<string> userRoles,
            CancellationToken cancellationToken = default)
        {
            var items = BuildMenuItems(route);
            return Task.FromResult(FilterByRoles(items, userRoles));
        }

        protected abstract IList<Menu> BuildMenuItems(string route);

        protected static IList<Menu> FilterByRoles(
            IList<Menu> items,
            IReadOnlyCollection<string> userRoles)
        {
            return items
                .Where(m =>
                    m.AllowedRoles.Count == 0 ||
                    m.AllowedRoles.Any(r => userRoles.Contains(r, StringComparer.OrdinalIgnoreCase)))
                .ToList();
        }

        protected static bool IsSelected(string route, string url)
        {
            if (string.IsNullOrWhiteSpace(route))
            {
                return url == "/";
            }

            if (url == "/")
            {
                return route == "/";
            }

            return route.Equals(url, StringComparison.OrdinalIgnoreCase) ||
                route.StartsWith(url + "/", StringComparison.OrdinalIgnoreCase);
        }

        protected static string SelectedClass(string route, string url) =>
            IsSelected(route, url) ? "active" : "";

        protected static string GenerateId(string content)
        {
            using var sha1 = SHA1.Create();
            var bytes = Encoding.UTF8.GetBytes(content);
            var hash = sha1.ComputeHash(bytes);
            return Convert.ToHexString(hash)[..8];
        }
    }
}
