using DS.Foundation.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Services.Extensions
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

            var types = assemblies.SelectMany(s => s.GetTypes())
                                        .Where(p => type.IsAssignableFrom(p) && p.IsClass);

            services.AddOptions();

            foreach (var t in types)
            {
                services.AddScoped(t);
            }

            return services;
        }

        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IServiceRepository[] repositories)
        {
            var type = typeof(IApplicationService);
            var assemblies = from r in repositories select r.GetType().Assembly;

            var types = assemblies.SelectMany(s => s.GetTypes())
                                        .Where(p => type.IsAssignableFrom(p) && p.IsClass);

            foreach (var t in types)
            {
                services.AddScoped(t);
            }

            return services;
        }

    }
}
