using Mapster;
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
        /// <summary>
        /// Se encarga de configurar las particularidades del mapeo objeto relacional utilizando Dapper
        /// </summary>
        /// <param name="services"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static IServiceCollection AddMapster(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();
            TypeAdapterConfig.GlobalSettings.Scan(assembly);
            return services;
        }
    }
}
