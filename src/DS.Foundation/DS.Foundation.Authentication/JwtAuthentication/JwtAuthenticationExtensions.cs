using DS.Foundation.Authentication.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DS.Foundation.Authentication.JwtAuthentication
{
    public static class JwtAuthenticationExtensions
    {
        public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddAuthentication()
                .AddJwtBearer(cfg =>
            {
                cfg.RequireHttpsMetadata = false;
                cfg.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateLifetime = false,
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    ValidateIssuerSigningKey = false,
                    SignatureValidator = delegate (string token, TokenValidationParameters parameters)
                    {
                        var jwt = new JsonWebToken(token);

                        return jwt;
                    },
                };
            });

            //convert authenticated token into a context item
            services.AddScoped<JwtAuthenticationMiddleware>();


            //convert context item into an injectable object
            services.AddScoped<DsToken>(sp =>
            {
                var context = sp.GetRequiredService<IHttpContextAccessor>().HttpContext!;
                var token = context.Items[DsToken.JwtAuthenticationMiddlewareObjectKey];
                return (DsToken)token!;
            });

        }
    }
}
