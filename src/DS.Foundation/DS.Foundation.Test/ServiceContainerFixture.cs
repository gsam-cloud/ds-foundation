using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Test
{
    public class ServiceContainerFixture : IDisposable
    {
        private readonly IServiceScope _scope;
        public ServiceContainerFixture()
        {
            var services = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                                    .SetBasePath(Directory.GetCurrentDirectory())
                                    .AddJsonFile("appsettings.json", false)
                                    .Build();

            services.AddSingleton<IConfiguration>(configuration);
            services.AddJwtAuthentication(configuration);
            services.AddFoundationServices(new IServiceRepository[]
            {
                new DS.Foundation.Services.ServiceRepository(),
                new DS.Foundation.Authentication.Services.ServiceRepository()
            });

            var serviceProvider = services.BuildServiceProvider();
            _scope = serviceProvider.CreateScope();
        }
        public void Dispose()
        {
            _scope.Dispose();
        }
        public T GetService<T>() where T : notnull
        {
            return _scope.ServiceProvider.GetRequiredService<T>();
        }
    }
}
