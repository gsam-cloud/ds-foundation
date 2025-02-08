using DS.Foundation.WebApi.Auth;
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
        private WebApiConsumer<ResponseContract<string>> client { get; set; }
        private string endpoint { get; set; }
        public WebApiSimpleAuthorizer(WebApiConsumerContext context, string endpoint = "/api/identity/sign-in")
        {
            client = new WebApiConsumer<ResponseContract<string>>(context);
            this.endpoint = endpoint;
        }

        public virtual WebApiAuthData Authorize(string username, string password)
        {
            var dto = new SignInDto { Username = username, Password = password };
            var response = client.SendAsJson(endpoint, "POST", dto);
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
