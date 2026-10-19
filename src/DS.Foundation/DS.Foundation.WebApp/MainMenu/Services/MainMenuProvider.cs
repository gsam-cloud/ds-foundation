using DS.Foundation.Authentication;
using DS.Foundation.WebApp.MainMenu.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace DS.Foundation.WebApp.MainMenu.Services
{
    public class MainMenuProvider : IMainMenuProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEnumerable<IMenuDataSource> _menuDataSources;
        private readonly MainMenuOptions _options;

        public MainMenuProvider(
            IHttpContextAccessor httpContextAccessor,
            IEnumerable<IMenuDataSource> menuDataSources)
            : this(httpContextAccessor, menuDataSources, Options.Create(new MainMenuOptions()))
        {
        }

        /// <summary>
        /// Creates the provider. The roles passed to the data sources are the user's general roles
        /// (<see cref="ClaimTypes.Role"/> claims, also split by '|') plus, when
        /// <see cref="MainMenuOptions.ApplicationCode"/> is set, the user's roles in that application.
        /// </summary>
        public MainMenuProvider(
            IHttpContextAccessor httpContextAccessor,
            IEnumerable<IMenuDataSource> menuDataSources,
            IOptions<MainMenuOptions> options)
        {
            _httpContextAccessor = httpContextAccessor;
            _menuDataSources = menuDataSources;
            _options = options.Value;
        }

        public async Task<IList<MenuViewModel>> GetMenuAsync(CancellationToken cancellationToken = default)
        {
            if (!_menuDataSources.Any())
            {
                throw new InvalidOperationException(
                    "No IMenuDataSource registered. Use AddWebAppMainMenu().AddMenuDataSource<T>().");
            }

            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HttpContext is not available.");

            var userRoles = GetUserRoles(httpContext.User);
            var route = httpContext.Request.Path;

            var mergedItems = new List<Menu>();
            var seenIds = new HashSet<string>();

            foreach (var source in _menuDataSources)
            {
                var items = await source.GetMenuItemsAsync(route, userRoles, cancellationToken);
                foreach (var item in items)
                {
                    if (seenIds.Add(item.ID))
                    {
                        mergedItems.Add(item);
                    }
                }
            }

            return BuildMenuTree(mergedItems, null);
        }

        private IReadOnlyList<string> GetUserRoles(ClaimsPrincipal user)
        {
            var roles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .SelectMany(c => c.Value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            if (!string.IsNullOrWhiteSpace(_options.ApplicationCode))
            {
                roles = roles.Concat(new UserHelper(user).GetApplicationRoles(_options.ApplicationCode));
            }

            return roles
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static IList<MenuViewModel> BuildMenuTree(IList<Menu> menuList, string? parentId)
        {
            var children = menuList.Where(x => x.ParentID == parentId).OrderBy(x => x.Order).ToList();
            if (!children.Any())
            {
                return new List<MenuViewModel>();
            }

            return children.Select(item => new MenuViewModel
            {
                ID = item.ID,
                ParentID = item.ParentID,
                Content = item.Content,
                Url = item.Url,
                SelectedClass = item.SelectedClass,
                OnClick = item.OnClick,
                Children = BuildMenuTree(menuList, item.ID)
            }).ToList();
        }
    }
}
