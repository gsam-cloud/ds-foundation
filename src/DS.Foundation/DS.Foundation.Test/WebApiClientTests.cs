using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApi.Authorizer;
using DS.Foundation.WebApi.Client;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Surface.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace DS.Foundation.Test
{
    public class WebApiClientTests
    {
        [Fact]
        public void WebApiAuthorizationClientTest()
        {

            var timeout = 10;
            var ctx = new Foundation.WebApi.Consumer.WebApiConsumerContext(timeout);
            ctx.ApiCode = "SIG";
            ctx.BaseUrl = "https://secure.sig2k.com/sigmasaas/comercial@sigma-ar/sigma/";
            ctx.KeepDataRecords = true;
            ctx.KeepSendRecords = true;

            var authorization = new WebApi.Security.WebApiAuthorization();
            authorization.Key = "X-Auth-Token";
            authorization.AccessToken = "comercial@sigma-ar:i2CO7ANbMvdJTFT38/iZrydhCLct3yw/Cvpv/97sGhw=";
            ctx.BagContainer.Add("Authorization", authorization);

            var client = new WebApi.Consumer.WebApiConsumer<List<object>>(ctx);
            var empresas = client.SendAsJson(new WebApi.Consumer.WebApiRequest("api/v10/ExportEmpresas", "GET"));
        }

        [Fact]
        public void YavuClientesExtractor()
        {
            var timeout = 100;
            var ctx = new WebApiClientContext(timeout);
            ctx.ApiCode = "YAVU-DATA";
            ctx.BaseUrl = "https://laespanola.yavuerp.com.ar:13310/yavuws";
            ctx.KeepDataRecords = true;
            ctx.KeepSendRecords = true;


            ctx.Authentication = new DS.Foundation.WebApi.Security.WebApiAuthentication();
            ctx.Authentication.Username = "axumws";
            ctx.Authentication.Password = "Viv1anar595";
            ctx.BagContainer.Add("Authentication", ctx.Authentication);

            var securityContext = new WebApiClientContext(timeout);
            securityContext.ApiCode = "YAVU-AUTH";
            securityContext.BaseUrl = "https://laespanola.yavuerp.com.ar:13310/yavuws";
            ctx.Authorizer = new WebApiOAuth2Authorizer(securityContext, "/token", "yavuMobile", "oauth2clientsecret");

            var clienteWebApiClient = new WebApiConsumer<List<dynamic>>(ctx);
            var request = new WebApiRequest();            
            request.Segment = "/clientes/mobile";
            request.Method = "POST";
            request.MediaType = "application/x-www-form-urlencoded";
            var clientes = clienteWebApiClient.SendAsJson(request);
        }


        [Fact]
        public void GetFoundationServices()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddFoundationServices(new IServiceRepository[]
            {
                new DS.Foundation.Services.ServiceRepository(),
                new DS.Foundation.Authentication.Services.ServiceRepository()
            });
        }


        public class PipelineDto
        {
            public int Id { get; set; }
            public string Code { get; set; } = "";
            public string Nombre { get; set; } = "";
        };
        [Fact]
        public void CrmTest()
        {
            var ctx = new WebApiClientContext();
            ctx.ApiCode = "CRM-DATA";
            ctx.BaseUrl = "https://crm.api.server.hqs.com.ar";
            ctx.Authentication = new WebApi.Security.WebApiAuthentication();
            ctx.Authentication.Username = "admin@email.com";
            ctx.Authentication.Password = "StartMeUp#2024";
            ctx.KeepSendRecords = true;
            ctx.KeepDataRecords = true;

            var authContext = new WebApiClientContext();
            authContext.ApiCode = "CRM-SEC";
            authContext.BaseUrl = "https://security.api.server.hqs.com.ar";
            authContext.KeepSendRecords = true;
            authContext.KeepDataRecords = true;

            ctx.Authorizer = new WebApiSimpleAuthorizer(authContext);
            var client = new WebApiClient<ResponseContract<List<PipelineDto>>>(ctx);
            var response = client.Execute("/api/pipeline/search", "POST", new SearchContract() { Text = "" });
            var productos = response.Data;
        }
    }
}