using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace DS.Foundation.Test.WebAppTests
{
    public class MainMenuProviderBehaviorTests
    {
        private sealed class FixedMenu : IMenuDataSource
        {
            private readonly IList<Menu> _items;

            public FixedMenu(params Menu[] items) => _items = items;

            public MenuRequestContext? LastContext { get; private set; }

            public Task<IList<Menu>> GetMenuItemsAsync(MenuRequestContext context)
            {
                LastContext = context;
                return Task.FromResult(_items);
            }
        }

        private static HttpContextAccessor CreateAccessor(string path = "/", params Claim[] claims)
        {
            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")) };
            httpContext.Request.Path = path;
            return new HttpContextAccessor { HttpContext = httpContext };
        }

        [Fact]
        public async Task GetMenuAsync_WithoutDataSources_Throws()
        {
            var provider = new MainMenuProvider(CreateAccessor(), Array.Empty<IMenuDataSource>());

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => provider.GetMenuAsync());
            Assert.Contains("AddMenuDataSource", exception.Message);
        }

        [Fact]
        public async Task GetMenuAsync_WithoutHttpContext_Throws()
        {
            var provider = new MainMenuProvider(new HttpContextAccessor(), new IMenuDataSource[] { new FixedMenu() });

            await Assert.ThrowsAsync<InvalidOperationException>(() => provider.GetMenuAsync());
        }

        [Fact]
        public async Task GetMenuAsync_PassesRouteAndDistinctRolesToDataSources()
        {
            var source = new FixedMenu();
            var provider = new MainMenuProvider(
                CreateAccessor("/orders", new Claim(ClaimTypes.Role, "admin"), new Claim(ClaimTypes.Role, "ADMIN|sales")),
                new IMenuDataSource[] { source });

            await provider.GetMenuAsync();

            Assert.NotNull(source.LastContext);
            Assert.Equal("/orders", source.LastContext.Route);
            Assert.Equal(new[] { "admin", "sales" }, source.LastContext.UserRoles);
        }

        [Fact]
        public async Task GetMenuAsync_PassesForwardedHostAsRequestAuthority()
        {
            var source = new FixedMenu();
            var accessor = CreateAccessor("/");
            accessor.HttpContext!.Request.Headers["X-Forwarded-Host"] = "app.example.com, proxy.internal";
            var provider = new MainMenuProvider(accessor, new IMenuDataSource[] { source });

            await provider.GetMenuAsync();

            Assert.Equal("app.example.com", source.LastContext?.RequestAuthority);
        }

        [Fact]
        public async Task GetMenuAsync_BuildsAnOrderedTreeAndKeepsTheFirstItemPerId()
        {
            var first = new FixedMenu(
                new Menu { ID = "b", Content = "B", Order = 2 },
                new Menu { ID = "a", Content = "A", Order = 1, Url = "/a", SelectedClass = "active", OnClick = "go()" },
                new Menu { ID = "a2", ParentID = "a", Content = "A2", Order = 2 },
                new Menu { ID = "a1", ParentID = "a", Content = "A1", Order = 1 });
            var second = new FixedMenu(
                new Menu { ID = "a", Content = "Duplicated", Order = 0 },
                new Menu { ID = "c", Content = "C", Order = 3 });
            var provider = new MainMenuProvider(CreateAccessor(), new IMenuDataSource[] { first, second });

            var menu = await provider.GetMenuAsync();

            Assert.Equal(new[] { "a", "b", "c" }, menu.Select(x => x.ID));
            var a = menu[0];
            Assert.Equal("A", a.Content);
            Assert.Equal("/a", a.Url);
            Assert.Equal("active", a.SelectedClass);
            Assert.Equal("go()", a.OnClick);
            Assert.Null(a.ParentID);
            Assert.Equal(new[] { "a1", "a2" }, a.Children.Select(x => x.ID));
            Assert.Equal("a", a.Children[0].ParentID);
            Assert.Empty(menu[1].Children);
        }
    }
}
