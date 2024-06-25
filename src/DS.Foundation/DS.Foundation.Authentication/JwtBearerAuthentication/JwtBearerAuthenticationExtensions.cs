using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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

            //convert authenticated token into a context item
            services.AddScoped<JwtBearerAuthenticationMiddleware>();


            //convert context item into an injectable object
            services.AddScoped<UserToken>(sp =>
            {
                var context = sp.GetRequiredService<IHttpContextAccessor>().HttpContext!;
                if (context.Items.ContainsKey(UserToken.AuthenticationObjectKey))
                {
                    var token = context.Items[UserToken.AuthenticationObjectKey];
                    return (UserToken)token!;
                }
                else
                {
                    var section = configuration.GetSection("System:Security:Enabled");
                    if (section != null)
                    {
                        var enabled = configuration.GetValue<bool>("System:Security:Enabled");
                        if (!enabled)
                        {
                            var token = new UserToken();
                            token.Username = "NOUSER";
                            token.TenantCode = "NOTENANT";
                            token.Roles.Add("SYS");
                            token.Roles.Add("OWN");
                            token.Roles.Add("USR");
                            return token;
                        }
                    }
                    return default!;
                }
            });
        }
    }
}
