using DS.Foundation.Authentication.Security;
using DS.Foundation.Extensions;
using DS.Foundation.WebApi.Client;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DS.Foundation.Test
{
    public class JsonWebTokenTests
        (ServiceContainerFixture _serviceContainer) 
        : IClassFixture<ServiceContainerFixture>
    {
        [Fact]
        public void JsonWebTokenTest_Encode()
        {
            
            var service = _serviceContainer.GetService<DsTokenService>();
            var jwt = service.CreateJwtFromUser(new DsToken()
            {
                User = "UserCode",
                Tenant = "TenantCode",
                Roles = new List<string>() { "A", "B", "C" }
            });


            var token = service.CreateTokenFromCookie(jwt);
            Assert.NotNull(token);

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