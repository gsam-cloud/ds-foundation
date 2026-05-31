using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public static class JwtBearerAuthorizationExtensions
    {
        public static IServiceCollection AddJwtBearerAuthorization(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthorization(x =>
            {
                x.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();
            });

            return services;
        }

        public static void UseJwtBearerAuthorization(this IApplicationBuilder app, IConfiguration configuration)
        {
            app.UseAuthorization();
        }

        [Obsolete("Use IApplicationBuilder overload and call MapControllers().RequireAuthorization() on WebApplication when needed.")]
        public static void UseJwtBearerAuthorization(this WebApplication app, IConfiguration configuration)
        {
            ((IApplicationBuilder)app).UseJwtBearerAuthorization(configuration);
            app.MapControllers().RequireAuthorization();
        }
    }
}
