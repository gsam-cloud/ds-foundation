using DS.Foundation.Authentication.Services;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using DS.Foundation.Services.TimeServices;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DS.Foundation.Test
{
    public class JsonWebTokenTests
        (ServiceContainerFixture _serviceContainer)
        : IClassFixture<ServiceContainerFixture>
    {
        [Fact]
        public void JsonWebTokenTest_Encode_Decode()
        {

            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var jwt = service.CreateJwtFromToken(new Authentication.UserToken()
            {
                Username = "UserCode",
                TenantCode = "TenantCode",
                Roles = new List<string>() { "A", "B", "C" }
            });


            var token = service.CreateTokenFromJwt(jwt);
            Assert.NotNull(token);
            Assert.Equal("UserCode", token.Username);
            Assert.Equal("TenantCode", token.TenantCode);
            Assert.Equal("A", token.Roles[0]);
            Assert.Equal("B", token.Roles[1]);
            Assert.Equal("C", token.Roles[2]);
        }

        [Fact]
        public void GetSystemTime()
        {
            var service = _serviceContainer.GetService<SystemDateTimeProviderService>();
            var time = service.GetNow();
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

    }
}