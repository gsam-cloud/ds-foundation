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
    }
}
