using DS.Foundation.WebApi.Client.Auth;

namespace DS.Foundation.Test
{
    public class WebApiClientTests
    {
        [Fact]
        public void WebApiAuthorizationClientTest()
        {

            var ctx = new Foundation.WebApi.Client.WebApiClientContext();
            ctx.ApiName = "sigma";
            ctx.BaseUrl = "https://secure.sig2k.com/sigmasaas/comercial@sigma-ar/sigma/";
            ctx.Authorization.AccessToken = "comercial@sigma-ar:i2CO7ANbMvdJTFT38/iZrydhCLct3yw/Cvpv/97sGhw=";

            var client = new WebApi.Client.Sigma.SigmaWebApiClient<object>(ctx);
            var empresas = client.Search("api/v10/ExportEmpresas", RestSharp.Method.GET);
        }
    }
}