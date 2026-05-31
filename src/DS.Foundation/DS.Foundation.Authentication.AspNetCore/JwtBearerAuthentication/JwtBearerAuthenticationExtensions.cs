using DS.Foundation.Authentication.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public static class JwtBearerAuthenticationExtensions
    {
        public static void AddJwtBearerAuthentication(this IServiceCollection services, IConfiguration configuration)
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

            services.AddHttpContextAccessor();
            services.AddScoped<JwtBearerAuthenticationMiddleware>();

            services.AddScoped<UserToken>(sp =>
            {
                var context = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;
                if (context != null && context.Items.ContainsKey(UserToken.AuthenticationObjectKey))
                {
                    var token = context.Items[UserToken.AuthenticationObjectKey];
                    return (UserToken)token;
                }
                return null;
            });
        }
    }
}
