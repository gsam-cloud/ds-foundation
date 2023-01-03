using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensions
{
    public interface IApplicationService
    {
    }

    public interface IFoundationService
    {
    }
    public static class DsServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            var type = typeof(IApplicationService);
            var applicationServices = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(s => s.GetTypes())
                                .Where(p => type.IsAssignableFrom(p) && p.IsClass);

            foreach (var appSvc in applicationServices)
            {
                services.AddScoped(appSvc);
            }

            return services;
        }

        public static IServiceCollection AddFoundationServices(this IServiceCollection services)
        {
            var type = typeof(IFoundationService);
            var applicationServices = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(s => s.GetTypes())
                                .Where(p => type.IsAssignableFrom(p) && p.IsClass);

            foreach (var appSvc in applicationServices)
            {
                services.AddScoped(appSvc);
            }

            return services;
        }
    }
}
