using DS.Foundation.Authentication.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DS.Foundation.Authentication.JwtAuthentication
{
    public static class JwtAuthenticationExtensions
    {
        public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<JwtAuthenticationMiddleware>();

            services.AddAuthentication(x =>
                    {
                        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                        x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                    });

                //.AddJwtBearer(c =>
                //{
                //    c.UseSecurityTokenValidators = false;
                //    c.TokenValidationParameters = new TokenValidationParameters
                //    {
                //        ValidIssuer = "system",
                //        ValidAudience = "system",
                //        IssuerSigningKey = new SymmetricSecurityKey(
                //            Encoding.UTF8.GetBytes("jArxMFEPHYfF9SGx49hAI1l2fWFexVsz")),
                //        ValidateIssuer = true,
                //        ValidateAudience = true,
                //        ValidateLifetime = true,
                //        ValidateIssuerSigningKey = true,
                //        //SignatureValidator = (token, _) => new JsonWebToken(token),
                //        RequireExpirationTime = true,
                //        ClockSkew = TimeSpan.Zero,
                //        RequireSignedTokens = true,
                //    };
                //});

            services.AddAuthorization(x =>
            {
                x.DefaultPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();
            });
        }
    }
}
