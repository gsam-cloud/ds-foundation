using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApp.MainMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.Services
{
    public interface IMenuDataSource : IApplicationService
    {
        Task<IList<Menu>> GetMenuItemsAsync(
            string route,
            IReadOnlyCollection<string> userRoles,
            CancellationToken cancellationToken = default);
    }
}
