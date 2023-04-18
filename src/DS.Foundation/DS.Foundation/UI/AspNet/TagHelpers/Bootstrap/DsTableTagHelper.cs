using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.IdentityModel.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UI.AspNet.TagHelpers.Bootstrap
{
    public class DsTableTagHelper : TagHelper
    {

        [HtmlAttributeName("form-action")]
        public string? FormAction { get; set; }

        [HtmlAttributeName("form-message")]
        public string? FormMessage { get; set; }

        [HtmlAttributeName("with-other-apps")]
        public string? WithOtherApps { get; set; }

        [HtmlAttributeName("data")]
        public List<dynamic>? Data { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "section";
            output.Attributes.Add("class", "col-xxl-3 col-xl-4 col-lg-5 col-md-6 col-sm-7 col-7 mt-5");
            output.TagMode = TagMode.StartTagAndEndTag;

            //this.AddWithSelfApp(output);
            //this.AddWithOhterApps(output);
            //this.AddRegisterOption(output);
        }

//        private void AddRegisterOption(TagHelperOutput output)
//        {
//            output.Content.AppendHtml(
//@"<div class=""d-flex justify-space-between align-items-center mb-3"">
//				<hr class=""bg-gray-300 w-100 mr-1"">
//			</div>");

//            output.Content.AppendHtml(@"<div class=""mt-1 mb-3"">
//				<span class=""text-muted"">¿Todavía sin cuenta?</span>
//				<a href=""/signup"" data-ga-action=""register_link"" data-ga-category=""sso_login"" data-ga-interaction=""true"" data-test-id=""btn-register"">
//					Quiero registrarme
//				</a>
//			</div>");
//            output.Content.AppendHtml(@"</div>");
//        }

//        private void AddWithOhterApps(TagHelperOutput output)
//        {
//            if (WithOtherApps == null) return;
//            if (!WithOtherApps.Contains(",")) return;


//            //other-apps
//            output.Content.AppendHtml(@"<div class=""with-other-apps"">");

//            output.Content.AppendHtml(
//                @"<div class=""d-flex justify-space-between align-items-center mb-3"">
//				<hr class=""bg-gray-300 w-100 mr-1"">
//			</div>");


//            output.Content.AppendHtml(@"
//<div class=""d-grid mb-3"">
//<button class=""btn btn-outline-danger text-start"">
//    <i class=""bi bi-google""></i><span class=""m-3"">Continuar con google</span>
//</button>
//</div>");

//            output.Content.AppendHtml(@"
//<div class=""d-grid mb-3"">
//<button class=""btn btn-outline-success text-start"">
//    <i class=""bi bi-microsoft""></i><span class=""m-3"">Continuar con microsoft</span>
//</button>
//</div>");

//            output.Content.AppendHtml(@"
//<div class=""d-grid mb-3"">
//<button class=""btn btn-outline-primary text-start"">
//    <i class=""bi bi-facebook""></i><span class=""m-3"">Continuar con facebook</span>
//</button>
//</div>");


//            output.Content.AppendHtml(@"</div>");

//        }

//        private void AddWithSelfApp(TagHelperOutput output)
//        {
//            //self-app
//            output.Content.AppendHtml(@"<div class=""with-self-app"">");
//            output.Content.AppendHtml(@"<h1 class=""h4 mt-3 mb-3 text-center"">Accede a tu cuenta</h1>");
//            ///form
//            output.Content.AppendHtml(@"<form action=""" + this.FormAction + @""" method=""post"" class=""form"">");

//            output.Content.AppendHtml(
//                @"<input type=""hidden"" name=""redirect"" value=""" + this.RedirectUrl + @""">");

//            output.Content.AppendHtml(
//                @"<div class=""mb-3"">
//                    <input class=""form-control"" name=""email"" type=""email"" placeholder=""email"">
//				</div>");

//            output.Content.AppendHtml(
//                @"<div class=""mb-3"">
//                    <input class=""form-control"" name=""password"" type=""password"" placeholder=""password"">
//				</div>");

//            if (!string.IsNullOrEmpty(this.FormMessage))
//            {
//                output.Content.AppendHtml(@"<div class=""alert alert-danger"" role=""alert"">" + this.FormMessage + @"</div>");
//            }

//            output.Content.AppendHtml(
//                @"<div class=""d-grid mb-3"">
//					<button class=""btn btn-primary"" type=""submit"">Iniciar sesión</button>
//				</div>");
//            output.Content.AppendHtml(@"</form>");

//            output.Content.AppendHtml(
//                @"<div class=""mt-1 mb-3"">
//				    <a href=""/remind-password"">He olvidado mi contraseña</a>
//			    </div>");

//            output.Content.AppendHtml(@"</div>");
//        }
    }
}
