using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApp.MainMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.Services
{
    public interface IMenuDataSource : IApplicationService
    {
        Task<IList<Menu>> GetMenuItemsAsync(global::DS.Foundation.WebApp.MainMenu.MenuRequestContext context);
    }
}