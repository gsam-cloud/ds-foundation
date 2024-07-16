using DS.Foundation.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DS.Foundation.Test
{
    public class WebApiClientTests
    {
        [Fact]
        public void WebApiAuthorizationClientTest()
        {

            var ctx = new Foundation.WebApi.Consumer.WebApiConsumerContext();
            ctx.ApiName = "sigma";
            ctx.BaseUrl = "https://secure.sig2k.com/sigmasaas/comercial@sigma-ar/sigma/";
            ctx.Authorization.AccessToken = "comercial@sigma-ar:i2CO7ANbMvdJTFT38/iZrydhCLct3yw/Cvpv/97sGhw=";

            var client = new WebApi.Consumer.WebApiConsumer(ctx);
            var empresas = client.Execute("api/v10/ExportEmpresas", "GET");
        }


        [Fact]
        public void GetFoundationServices()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddFoundationServices(new IServiceRepository[]
            { 
                new DS.Foundation.ServiceRepository(),
                new DS.Foundation.Authentication.ServiceRepository() 
            });
        }

    }
}