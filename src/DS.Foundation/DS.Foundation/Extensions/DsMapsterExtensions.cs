//using Mapster;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensions
{
    public static class MapsterExtensions
    {
        public static IServiceCollection AddMapsterTypeAdapters(this IServiceCollection services)
        {
            Assembly executingAssembly = Assembly.GetCallingAssembly();
            //TypeAdapterConfig.GlobalSettings.Scan(executingAssembly);
            return services;
        }

        public static IServiceCollection AddMapsterTypeAdapters(this IServiceCollection services, params Assembly[] assemblies)
        {
            //TypeAdapterConfig.GlobalSettings.Scan(assemblies);
            return services;
        }
    }
}
