using DS.Foundation.Authentication.JwtAuthentication;
using DS.Foundation.Authentication.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public static class ApiKeyAuthenticationExtensions
    {
        public static void AddApiKeyAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ApiKeyAuthorizationFilter>();
            services.AddScoped<IApiKeyValidator, ApiKeyValidator>();
        }

    }
}
