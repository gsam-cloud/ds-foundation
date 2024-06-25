using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public static class JwtBearerAuthorizationExtensions
    {
        public static void AddJwtBearerAuthorization(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthorization(x =>
            {
                x.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();
            });
        }

        public static void UseJwtBearerAuthorization(this WebApplication app, IConfiguration configuration)
        {
            app.UseAuthorization();
            app.UseMiddleware<JwtBearerAuthenticationMiddleware>();

            var section = configuration.GetSection("System:Security:Enabled");
            if (section != null)
            {
                var enabled = configuration.GetValue<bool>("System:Security:Enabled");
                if (!enabled)
                {
                    app.MapControllers();
                }
                else
                {
                    app.MapControllers().RequireAuthorization();
                }
            }
            else
            {
                app.MapControllers().RequireAuthorization();
            }
        }
    }
}
