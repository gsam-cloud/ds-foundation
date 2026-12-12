using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApp.MainMenu.PublishedMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.PublishedMenu
{
    /// <summary>
    /// Loads the full published menu tree (HTTP, cache policy, and failure handling belong to the host app).
    /// </summary>
    public interface IPublishedMenuTreeLoader : IApplicationService
    {
        Task<IReadOnlyList<PublishedMenuModule>> LoadAsync(CancellationToken cancellationToken);
    }
}