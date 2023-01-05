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
            services.AddAuthentication(DsCookieAuthenticationDefaults.AuthenticationScheme)
                .AddScheme<DsCookieAuthenticationSchemeOptions, DsCookieAuthenticationSchemeHandler>
                (
                    DsCookieAuthenticationDefaults.AuthenticationScheme,
                    opts =>
                    {
                        opts.SignInBaseUrl = options.SignInUrl;
                        opts.Cookie.Name = options.CookieName;
                    }
                );

            return services;
        }
    }
}
