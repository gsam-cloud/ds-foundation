using DS.Foundation.WebApp.MainMenu.Services;
using Microsoft.AspNetCore.Mvc;

namespace DS.Foundation.WebApp.MainMenu.ViewComponents
{
    public class MainMenuViewComponent : ViewComponent
    {
        private readonly IMainMenuProvider _mainMenuProvider;

        public MainMenuViewComponent(IMainMenuProvider mainMenuProvider)
        {
            _mainMenuProvider = mainMenuProvider;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await _mainMenuProvider.GetMenuAsync();
            return View("_MainMenuPartial", items);
        }
    }
}
