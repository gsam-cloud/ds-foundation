using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Authentication.Configuration
{
    public static class AuthenticationServiceCollectionExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddOptions<JwtAuthenticationOptions>()
                .Bind(configuration.GetSection(JwtAuthenticationOptions.SectionName));

            return services;
        }
    }
}
