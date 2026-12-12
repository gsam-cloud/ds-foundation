using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;

namespace DS.Foundation.Test.WebAppTests
{
    public class MenuDataSourceBaseTests
    {
        private sealed class TestMenuDataSource : MenuDataSourceBase
        {
            public string BuiltForRoute { get; private set; }

            protected override IList<Menu> BuildMenuItems(MenuRequestContext context)
            {
                BuiltForRoute = context.Route;
                return new List<Menu>
                {
                    new Menu { ID = "public" },
                    new Menu { ID = "admin", AllowedRoles = new List<string> { "Admin" } },
                    new Menu { ID = "sales", AllowedRoles = new List<string> { "sales", "manager" } },
                };
            }

            public static bool CallIsSelected(string route, string url) => IsSelected(route, url);

            public static string CallSelectedClass(string route, string url) => SelectedClass(route, url);

            public static string CallGenerateId(string content) => GenerateId(content);
        }

        [Fact]
        public async Task GetMenuItemsAsync_FiltersByRolesCaseInsensitively()
        {
            var source = new TestMenuDataSource();

            var items = await source.GetMenuItemsAsync(new MenuRequestContext
            {
                Route = "/home",
                UserRoles = new[] { "ADMIN" }
            });

            Assert.Equal("/home", source.BuiltForRoute);
            Assert.Equal(new[] { "public", "admin" }, items.Select(x => x.ID));
        }

        [Fact]
        public async Task GetMenuItemsAsync_WithoutRoles_ReturnsOnlyPublicItems()
        {
            var items = await new TestMenuDataSource().GetMenuItemsAsync(new MenuRequestContext
            {
                Route = "/",
                UserRoles = Array.Empty<string>()
            });

            Assert.Equal(new[] { "public" }, items.Select(x => x.ID));
        }

        [Theory]
        [InlineData("", "/", true)]
        [InlineData(null, "/orders", false)]
        [InlineData("/", "/", true)]
        [InlineData("/orders", "/", false)]
        [InlineData("/Orders", "/orders", true)]
        [InlineData("/orders/5", "/orders", true)]
        [InlineData("/ordersarchive", "/orders", false)]
        [InlineData("/customers", "/orders", false)]
        public void IsSelected_MatchesTheRouteOrItsChildren(string route, string url, bool expected)
        {
            Assert.Equal(expected, TestMenuDataSource.CallIsSelected(route, url));
            Assert.Equal(expected ? "active" : "", TestMenuDataSource.CallSelectedClass(route, url));
        }

        [Fact]
        public void GenerateId_IsStableAndEightHexCharacters()
        {
            var id = TestMenuDataSource.CallGenerateId("Ventas");

            Assert.Equal(id, TestMenuDataSource.CallGenerateId("Ventas"));
            Assert.NotEqual(id, TestMenuDataSource.CallGenerateId("Compras"));
            Assert.Matches("^[0-9A-F]{8}$", id);
        }
    }
}
