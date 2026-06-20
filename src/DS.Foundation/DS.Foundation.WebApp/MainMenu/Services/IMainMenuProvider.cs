using DS.Foundation.WebApp.MainMenu.Models;

namespace DS.Foundation.WebApp.MainMenu.Services
{
    public interface IMainMenuProvider
    {
        Task<IList<MenuViewModel>> GetMenuAsync(CancellationToken cancellationToken = default);
    }
}
