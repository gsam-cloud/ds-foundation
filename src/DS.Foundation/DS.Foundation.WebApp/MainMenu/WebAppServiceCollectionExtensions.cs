using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.WebApp.MainMenu
{
    public static class WebAppServiceCollectionExtensions
    {
        public static MainMenuBuilder AddWebAppMainMenu(this IServiceCollection services)
        {
            return services.AddWebAppMainMenu(_ => { });
        }

        /// <summary>
        /// Registers the main menu (<see cref="IMainMenuProvider"/>, scoped), <see cref="Microsoft.AspNetCore.Http.IHttpContextAccessor"/>
        /// and <see cref="MainMenuOptions"/>.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configure">Sets the options, for example the current application code.</param>
        /// <returns>A builder to add the menu data sources.</returns>
        public static MainMenuBuilder AddWebAppMainMenu(this IServiceCollection services, Action<MainMenuOptions> configure)
        {
            services.AddHttpContextAccessor();
            services.AddOptions<MainMenuOptions>().Configure(configure);
            services.AddScoped<IMainMenuProvider, MainMenuProvider>();
            return new MainMenuBuilder(services);
        }
    }
}
