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
    public class WebApiSimpleAuthorizer : IWebApiAuthorizer
    {
        private WebApiClient<ResponseContract<string>> client { get; set; }
        private string endpoint { get; set; }
        public WebApiSimpleAuthorizer(WebApiClientContext context, string endpoint = "/api/identity/sign-in")
        {
            var newContext = context.Clone();

            //clean authentication and authorization because will use an anonymous endpoint
            newContext.Authentication = null!;
            newContext.Authorization = null!;
            newContext.BaseUrl = context.SecurityBaseUrl; //very important !!!

            this.client = new WebApiClient<ResponseContract<string>>(newContext);
            this.endpoint = endpoint;
        }

        public virtual WebApiAuthData Authorize(string username, string password)
        {
            var dto = new SignInDto { Username = username, Password = password };
            var response = this.client.Execute(endpoint, "POST", dto);
            if (response.Success)
            {
                return new WebApiAuthData() { AccessToken = response.Data }; 
            }
            else
            {
                return new WebApiAuthData();
            }
        }
    }
}
