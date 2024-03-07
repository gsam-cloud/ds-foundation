using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensions
{

    public interface IFoundationService
    {
    }

    public interface IApplicationService
    {
    }

    public static class DsServiceExtensions
    {
        public static IServiceCollection AddFoundationServices(
            this IServiceCollection services,
            IServiceRepository[] repositories)
        {
            var type = typeof(IFoundationService);
            var assemblies = from r in repositories select r.GetType().Assembly;

            var applicationServices = assemblies.SelectMany(s => s.GetTypes())
                                        .Where(p => type.IsAssignableFrom(p) && p.IsClass);

            foreach (var appSvc in applicationServices)
            {
                services.AddScoped(appSvc);
            }

            return services;
        }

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

    }
}
