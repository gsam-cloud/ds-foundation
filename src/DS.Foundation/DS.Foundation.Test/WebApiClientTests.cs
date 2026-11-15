using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using DS.Foundation.Test.WebApiConsumers;
using DS.Foundation.WebApi.Authorizer;
using DS.Foundation.WebApi.Client;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Security;
using DS.Foundation.WebApi.Surface.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Test
{
    public class WebApiClientTests
    {
        [Fact]
        public void WebApiConsumer_SendsCustomAuthorizationHeaderAndDeserializesJson()
        {
            using var server = new LocalHttpServer((path, headers) =>
            {
                Assert.Equal("api/v10/ExportEmpresas", path);
                Assert.Equal("test-token", headers["X-Auth-Token"]);
                return (200, "[{\"id\":1}]");
            });

            var ctx = new WebApiConsumerContext
            {
                ApiCode = "SIG",
                BaseUrl = server.BaseUrl,
                KeepDataRecords = true,
                KeepSendRecords = true,
            };
            ctx.BagContainer.Add("Authorization", new WebApiAuthorization
            {
                Key = "X-Auth-Token",
                AccessToken = "test-token",
            });

            var client = new WebApiConsumer<List<Dictionary<string, object>>>(ctx);
            var empresas = client.SendAsJson(new WebApiRequest("api/v10/ExportEmpresas", "GET"));

            Assert.Single(empresas);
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
        }

        [Fact(Skip = "Integration test: requires external CRM APIs.")]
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