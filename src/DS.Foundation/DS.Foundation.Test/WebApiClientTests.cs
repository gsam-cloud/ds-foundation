using DS.Foundation.Extensions;
using DS.Foundation.WebApi.Authorizer;
using DS.Foundation.WebApi.Client;
using DS.Foundation.WebApi.Surface.Contracts;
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
            ctx.Authorization = new WebApi.Security.WebApiAuthorization();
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
            ctx.ApiName = "CRM";
            ctx.BaseUrl = "https://crm.api.server.hqs.com.ar";
            //ctx.BaseUrl = "https://localhost:7249";
            ctx.SecurityBaseUrl = "https://security.api.server.hqs.com.ar";
            ctx.Authentication = new WebApi.Security.WebApiAuthentication();
            ctx.Authentication.Username = "admin@email.com";
            ctx.Authentication.Password = "StartMeUp#2024";
            ctx.Authorizer = new WebApiSimpleAuthorizer(ctx);
            var client = new WebApiClient<ResponseContract<List<PipelineDto>>>(ctx);
            var response = client.Execute("/api/pipeline/search", "POST", new { Text = "" });
            var productos = response.Data;
        }


        [Fact]
        public void SupportedHttpMethodsTest()
        {
            var ctx = new WebApiClientContext();
            string[] defaultMethods = { 
                "get",
                "POst",
                "PUT",
                "DeLeTe",
                "patCh",
                "Trace",
                "HeaD",
                "CoNNect",
                "oPTIONs",
            };

            foreach (var i in defaultMethods) {
                if (!ctx.SupportedHttpMethods.Contains(i)) {
                    throw new Exception($"FAIL: default method {i} is not supported, or char case was not ignored");
                }
            }

            if (ctx.SupportedHttpMethods.Add("GEt")) {
                throw new Exception("FAIL: added an already supported method");
            }

            string newMethod = "newMethod";
            ctx.SupportedHttpMethods.Add(newMethod);
            if (!ctx.SupportedHttpMethods.Contains(newMethod)) {
                throw new Exception("FAIL: custom method was not added");
            }

            if (!ctx.SupportedHttpMethods.Remove(newMethod)) {
                throw new Exception("FAIL: custom method was not removed");
            }
        }
    }
}