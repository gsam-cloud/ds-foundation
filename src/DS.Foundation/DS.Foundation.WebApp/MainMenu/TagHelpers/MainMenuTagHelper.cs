using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DS.Foundation.WebApp.MainMenu.TagHelpers
{
    [HtmlTargetElement("ds-main-menu")]
    public class MainMenuTagHelper : TagHelper
    {
        private readonly IViewComponentHelper _viewComponentHelper;

        public MainMenuTagHelper(IViewComponentHelper viewComponentHelper)
        {
            _viewComponentHelper = viewComponentHelper;
        }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = default!;

        public override async Task ProcessAsync(
            TagHelperContext context,
            TagHelperOutput output)
        {
            if (_viewComponentHelper is IViewContextAware contextable)
            {
                contextable.Contextualize(ViewContext);
            }

            var content = await _viewComponentHelper.InvokeAsync("MainMenu");

            output.TagName = null;
            output.Content.SetHtmlContent(content);
        }
    }
}
