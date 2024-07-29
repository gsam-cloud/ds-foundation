using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Client;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Authorizer
{
    public class SignInDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
    public class WebApiBearerAuthorizer : IWebApiAuthorizer
    {
        private WebApiClient<ResponseContract<string>> client { get; set; }
        private WebApiClientContext context { get; set; }
        public WebApiBearerAuthorizer(WebApiClientContext context)
        {
            this.context = context;
            this.client = new WebApiClient<ResponseContract<string>>(context);
        }

        public string Authorize(string username, string password)
        {
            var dto = new SignInDto { Username = username, Password = password };
            var response = this.client.Execute("/api/identity/sign-in", "POST", dto);
            if (response.Success)
            {                
                return response.Data;
            }
            else
            {
                return "";
            }
        }
    }
}
