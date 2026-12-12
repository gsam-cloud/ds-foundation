using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.Extensions.Options;

namespace DS.Foundation.WebApp.MainMenu.PublishedMenu
{
    /// <summary>
    /// <see cref="IMenuDataSource"/> that flattens a tree from <see cref="IPublishedMenuTreeLoader"/>.
    /// Role filtering is not applied (<see cref="Menu.AllowedRoles"/> stays empty); the publisher is responsible for visibility.
    /// </summary>
    public sealed class PublishedMenuTreeDataSource : IMenuDataSource
    {
        private readonly IPublishedMenuTreeLoader _loader;
        private readonly PublishedMenuTreeOptions _options;

        public PublishedMenuTreeDataSource(
            IPublishedMenuTreeLoader loader,
            IOptions<PublishedMenuTreeOptions> options)
        {
            _loader = loader;
            _options = options.Value;
        }

        public async Task<IList<Menu>> GetMenuItemsAsync(global::DS.Foundation.WebApp.MainMenu.MenuRequestContext context)
        {
            if (string.IsNullOrWhiteSpace(_options.SystemCode))
            {
                throw new InvalidOperationException(
                    $"{nameof(PublishedMenuTreeOptions.SystemCode)} must be configured for {nameof(PublishedMenuTreeDataSource)}.");
            }

            var modules = await _loader.LoadAsync(context.CancellationToken);
            return PublishedMenuTreeMapper.FlattenForMainMenu(
                modules,
                _options.SystemCode,
                context.Route,
                context.RequestAuthority);
        }
    }
}