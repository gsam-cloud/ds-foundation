using System.Globalization;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.PublishedMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.PublishedMenu
{
    /// <summary>
    /// Flattens a published menu module tree into <see cref="Menu"/> items for the main navbar
    /// (descendants of each root item under the selected system).
    /// </summary>
    public static class PublishedMenuTreeMapper
    {
        public static PublishedMenuModule? FindModule(IEnumerable<PublishedMenuModule>? modules, string code) =>
            modules?.FirstOrDefault(module =>
                string.Equals(module.Code?.Trim(), code, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Produces flat menu items for <paramref name="systemCode"/>; visibility is expected to come from the publisher.
        /// Disabled nodes are omitted and their descendants are not traversed (defensive; the publisher should not send them).
        /// </summary>
        public static IList<Menu> FlattenForMainMenu(
            IEnumerable<PublishedMenuModule>? modules,
            string systemCode,
            string route,
            string? requestAuthority)
        {
            var items = new List<Menu>();
            var module = FindModule(modules, systemCode);

            if (module == null || module.Disabled)
            {
                return items;
            }

            var normalizedSystem = module.Code?.Trim() ?? string.Empty;

            foreach (var root in module.Items)
            {
                if (root.Disabled)
                {
                    continue;
                }

                AddNodes(root.Children, null, normalizedSystem, route, requestAuthority, items);
            }

            return items;
        }

        public static string ComposeItemId(string systemCode, long code) =>
            string.IsNullOrEmpty(systemCode)
                ? code.ToString(CultureInfo.InvariantCulture)
                : systemCode + ":" + code.ToString(CultureInfo.InvariantCulture);

        private static void AddNodes(
            IEnumerable<PublishedMenuNode>? nodes,
            string? parentId,
            string systemCode,
            string route,
            string? requestAuthority,
            List<Menu> items)
        {
            if (nodes == null)
            {
                return;
            }

            foreach (var node in nodes)
            {
                if (node.Disabled)
                {
                    continue;
                }

                var id = ComposeItemId(systemCode, node.Code);
                var url = PublishedMenuUrlBuilder.BuildUrl(node.BaseUrl, node.Segment, requestAuthority);

                items.Add(new Menu
                {
                    ID = id,
                    ParentID = parentId,
                    Content = node.Name,
                    Url = url,
                    Order = node.SortOrder,
                    AllowedRoles = new List<string>(),
                    SelectedClass = SelectedClass(route, url)
                });

                AddNodes(node.Children, id, systemCode, route, requestAuthority, items);
            }
        }

        private static string SelectedClass(string route, string url)
        {
            bool selected;
            if (string.IsNullOrWhiteSpace(route))
            {
                selected = url == "/";
            }
            else if (url == "/")
            {
                selected = route == "/";
            }
            else
            {
                selected = route.Equals(url, StringComparison.OrdinalIgnoreCase)
                    || route.StartsWith(url + "/", StringComparison.OrdinalIgnoreCase);
            }

            return selected ? "active" : string.Empty;
        }
    }
}