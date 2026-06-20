using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.WebApp.MainMenu
{
    public static class WebAppServiceCollectionExtensions
    {
        public static MainMenuBuilder AddWebAppMainMenu(this IServiceCollection services)
        {
            services.AddScoped<IMainMenuProvider, MainMenuProvider>();
            return new MainMenuBuilder(services);
        }
    }
}
