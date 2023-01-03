using DS.Foundation.Configuration.Options.DS;
using DS.Foundation.Security.Authentication.Cookie;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensions
{
    public static class DsAuthenticationExtensions
    {
        public static IServiceCollection AddDsCookieAuthentication(this IServiceCollection services, DsIdentityOptions options)
        {
            services.AddAuthentication(DinamoCookieAuthenticationDefaults.AuthenticationScheme)
                .AddScheme<DinamoCookieAuthenticationSchemeOptions, DinamoCookieAuthenticationSchemeHandler>
                (
                    DinamoCookieAuthenticationDefaults.AuthenticationScheme,
                    opts =>
                    {
                        opts.SignInBaseUrl = options.SignInUrl;
                    }
                );

            return services;
        }
    }
}
