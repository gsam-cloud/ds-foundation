using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public static class ApiKeyAuthenticationExtensions
    {
        public static void AddApiKeyAuthentication(this IServiceCollection services)
        {
            services.AddSingleton<ApiKeyAuthorizationFilter>();
            services.AddSingleton<IApiKeyValidator, ApiKeyValidator>();
        }
    }
}
