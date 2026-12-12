using DS.Foundation.WebApp.MainMenu.PublishedMenu;
using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.WebApp.MainMenu
{
    public sealed class MainMenuBuilder
    {
        private readonly IServiceCollection _services;

        internal MainMenuBuilder(IServiceCollection services)
        {
            _services = services;
        }

        public MainMenuBuilder AddMenuDataSource<TDataSource>()
            where TDataSource : class, IMenuDataSource
        {
            _services.AddScoped<IMenuDataSource, TDataSource>();
            return this;
        }

        /// <summary>
        /// Registers <see cref="PublishedMenuTreeDataSource"/> and configures <see cref="PublishedMenuTreeOptions"/>.
        /// The app must register <see cref="IPublishedMenuTreeLoader"/>.
        /// </summary>
        public MainMenuBuilder AddPublishedMenuTreeDataSource(Action<PublishedMenuTreeOptions> configure)
        {
            _services.AddOptions<PublishedMenuTreeOptions>().Configure(configure);
            return AddMenuDataSource<PublishedMenuTreeDataSource>();
        }
    }
}
