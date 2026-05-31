using DS.Foundation.Authentication.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public static class JwtBearerAuthenticationExtensions
    {
        public static IServiceCollection AddJwtBearerAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddJwtAuthentication(configuration);

            var jwtOptions = configuration.GetSection(JwtAuthenticationOptions.SectionName).Get<JwtAuthenticationOptions>();
            if (jwtOptions == null)
            {
                jwtOptions = new JwtAuthenticationOptions();
            }

            jwtOptions.Validate();
            var validationParameters = JwtTokenValidation.CreateValidationParameters(jwtOptions);

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(cfg =>
                {
                    cfg.RequireHttpsMetadata = jwtOptions.RequireHttpsMetadata;
                    cfg.TokenValidationParameters = validationParameters;
                });

            services.AddHttpContextAccessor();
            services.AddScoped<UserToken>(sp =>
            {
                var context = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
                if (context?.User == null)
                {
                    return null;
                }

                return UserTokenMapper.FromClaimsPrincipal(context.User);
            });

            return services;
        }
    }
}
