using DS.Foundation.WebApi.Client.Auth;

namespace DS.Foundation.Test
{
    public class WebApiClientTests
    {
        [Fact]
        public void WebApiAuthorizationClientTest()
        {

            var ctx = new Foundation.WebApi.Client.WebApiIntegratorContext();
            ctx.ApiName = "iol";
            ctx.BaseUrl = "https://api.invertironline.com/";
            ctx.Authentication = new DS.Foundation.WebApi.Client.Auth.WebApiAuthentication();
            ctx.Authentication.Username = "hcasado@gmail.com";
            ctx.Authentication.Password = "Viktor$74PB";
            ctx.AuthorizationClient = new WebApiAuthorizer(ctx);

            var client = new WebApi.Client.WebApiClient<object>(ctx);
            var operaciones = client.Search("api/v2/operaciones", RestSharp.Method.GET);
        }
    }
}