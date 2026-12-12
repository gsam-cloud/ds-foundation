using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;
using DS.Foundation.WebApp.MainMenu.TagHelpers;
using DS.Foundation.WebApp.MainMenu.ViewComponents;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DS.Foundation.Test.WebAppTests
{
    public class MenuController : Controller
    {
        public IActionResult Index() => ViewComponent("MainMenu");
    }

    public class MainMenuRenderingTests
    {
        private sealed class TestMenuDataSource : MenuDataSourceBase
        {
            protected override IList<Menu> BuildMenuItems(global::DS.Foundation.WebApp.MainMenu.MenuRequestContext context) => new List<Menu>
            {
                new Menu { ID = "home", Content = "Inicio", Url = "/", Order = 1 },
                new Menu { ID = "admin", Content = "Administración", Order = 2 },
                new Menu { ID = "users", ParentID = "admin", Content = "Usuarios", Url = "/users", Order = 1 },
                new Menu { ID = "security", ParentID = "admin", Content = "Seguridad", Order = 2 },
                new Menu { ID = "keys", ParentID = "security", Content = "Claves", Order = 1 },
            };
        }

        private sealed class FakeMainMenuProvider : IMainMenuProvider
        {
            public IList<MenuViewModel> Items { get; } = new List<MenuViewModel> { new MenuViewModel { ID = "x" } };

            public Task<IList<MenuViewModel>> GetMenuAsync(CancellationToken cancellationToken = default) => Task.FromResult(Items);
        }

        private sealed class FakeViewComponentHelper : IViewComponentHelper, IViewContextAware
        {
            public ViewContext ContextualizedWith { get; private set; }

            public object InvokedName { get; private set; }

            public void Contextualize(ViewContext viewContext) => ContextualizedWith = viewContext;

            public Task<IHtmlContent> InvokeAsync(string name, object arguments)
            {
                InvokedName = name;
                return Task.FromResult<IHtmlContent>(new HtmlString("<li>menu</li>"));
            }

            public Task<IHtmlContent> InvokeAsync(Type componentType, object arguments) => throw new NotSupportedException();
        }

        [Fact]
        public async Task MainMenuViewComponent_RendersNestedMenuWithThePartialView()
        {
            using var host = await new HostBuilder()
                .ConfigureWebHost(webHost => webHost
                    .UseTestServer()
                    .ConfigureServices(services =>
                    {
                        services.AddControllersWithViews()
                            .AddApplicationPart(typeof(MainMenuViewComponent).Assembly)
                            .AddApplicationPart(typeof(MainMenuRenderingTests).Assembly);
                        services.AddWebAppMainMenu().AddMenuDataSource<TestMenuDataSource>();
                    })
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(endpoints => endpoints.MapControllerRoute("default", "{controller=Menu}/{action=Index}"));
                    }))
                .StartAsync();

            var html = await host.GetTestClient().GetStringAsync("/");

            Assert.Contains("href=\"/\"", html);
            Assert.Contains("Inicio", html);
            Assert.Contains("nav-item dropdown", html);
            Assert.Contains("data-bs-toggle=\"dropdown\"", html);
            Assert.Contains("href=\"/users\"", html);
            Assert.Contains("nav-item dropdown-submenu", html);
            Assert.Contains("Claves", html);
            Assert.Contains("href=\"#\"", html);
        }

        [Fact]
        public async Task MainMenuViewComponent_ReturnsThePartialWithTheMenu()
        {
            var provider = new FakeMainMenuProvider();

            var result = await new MainMenuViewComponent(provider).InvokeAsync();

            var view = Assert.IsType<Microsoft.AspNetCore.Mvc.ViewComponents.ViewViewComponentResult>(result);
            Assert.Equal("_MainMenuPartial", view.ViewName);
            Assert.Same(provider.Items, view.ViewData.Model);
        }

        [Fact]
        public async Task MainMenuTagHelper_ReplacesTheTagWithTheViewComponentContent()
        {
            var helper = new FakeViewComponentHelper();
            var viewContext = new ViewContext();
            var tagHelper = new MainMenuTagHelper(helper) { ViewContext = viewContext };
            var context = new TagHelperContext(new TagHelperAttributeList(), new Dictionary<object, object>(), "id");
            var output = new TagHelperOutput("ds-main-menu", new TagHelperAttributeList(),
                (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

            await tagHelper.ProcessAsync(context, output);

            Assert.Same(viewContext, helper.ContextualizedWith);
            Assert.Equal("MainMenu", helper.InvokedName);
            Assert.Null(output.TagName);
            Assert.Equal("<li>menu</li>", output.Content.GetContent());
        }

        [Fact]
        public void AddWebAppMainMenu_RegistersProviderOptionsAndDataSources()
        {
            var services = new ServiceCollection();

            services.AddWebAppMainMenu(options => options.ApplicationCode = "CRM")
                .AddMenuDataSource<TestMenuDataSource>();

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            Assert.IsType<MainMenuProvider>(scope.ServiceProvider.GetRequiredService<IMainMenuProvider>());
            Assert.IsType<TestMenuDataSource>(Assert.Single(scope.ServiceProvider.GetServices<IMenuDataSource>()));
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>());
            Assert.Equal("CRM", scope.ServiceProvider.GetRequiredService<IOptions<MainMenuOptions>>().Value.ApplicationCode);
        }

        [Fact]
        public void AddWebAppMainMenu_WithoutConfiguration_UsesEmptyApplicationCode()
        {
            var services = new ServiceCollection();

            services.AddWebAppMainMenu();

            using var provider = services.BuildServiceProvider();
            Assert.Equal("", provider.GetRequiredService<IOptions<MainMenuOptions>>().Value.ApplicationCode);
        }
    }
}
