using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace DS.Foundation.Test
{
    public class MainMenuProviderTests
    {
        private sealed class TestMenu : MenuDataSourceBase
        {
            protected override IList<Menu> BuildMenuItems(global::DS.Foundation.WebApp.MainMenu.MenuRequestContext context) => new List<Menu>
            {
                new Menu { ID = "public", Content = "Público", Order = 1 },
                new Menu { ID = "admin", Content = "Administración", Order = 2, AllowedRoles = new List<string> { "admin" } },
                new Menu { ID = "sales", Content = "Ventas", Order = 3, AllowedRoles = new List<string> { "SELLER" } },
            };
        }

        private static async Task<List<string>> GetMenuIds(string applicationCode, params Claim[] claims)
        {
            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")),
            };
            var provider = new MainMenuProvider(
                new HttpContextAccessor { HttpContext = httpContext },
                new IMenuDataSource[] { new TestMenu() },
                Options.Create(new MainMenuOptions { ApplicationCode = applicationCode }));

            var menu = await provider.GetMenuAsync();
            return menu.Select(x => x.ID).ToList();
        }

        private static Claim ApplicationRoles(string json) =>
            new Claim("ApplicationRoles", json, JsonClaimValueTypes.Json);

        [Fact]
        public async Task WithoutApplicationCode_UsesOnlyGeneralRoles()
        {
            var ids = await GetMenuIds("",
                new Claim(ClaimTypes.Role, "admin"),
                ApplicationRoles("{\"A\":\"CRM\",\"R\":[\"SELLER\"]}"));

            Assert.Equal(new[] { "public", "admin" }, ids);
        }

        [Fact]
        public async Task SplitsGeneralRolesSeparatedByPipe()
        {
            var ids = await GetMenuIds("", new Claim(ClaimTypes.Role, "other|admin"));

            Assert.Equal(new[] { "public", "admin" }, ids);
        }

        [Fact]
        public async Task WithApplicationCode_AddsRolesOfThatApplication()
        {
            var ids = await GetMenuIds("crm",
                ApplicationRoles("{\"A\":\"CRM\",\"R\":[\"SELLER\"]}"),
                ApplicationRoles("{\"A\":\"ERP\",\"R\":[\"admin\"]}"));

            Assert.Equal(new[] { "public", "sales" }, ids);
        }
    }
}
