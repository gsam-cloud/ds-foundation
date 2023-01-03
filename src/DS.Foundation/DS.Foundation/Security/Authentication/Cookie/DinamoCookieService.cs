using DS.Foundation.Configuration.Options;
using DS.Foundation.Extensions;
using DS.Foundation.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security.Authentication.Cookie
{
    public class DinamoCookieService : IFoundationService
    {
        DinamoCryptographyService cryptographyService;
        IConfiguration configuration;
        SecurityOptions security;
        ICookieManager cookieManager;

        string key;
        Microsoft.AspNetCore.Http.CookieOptions options;

        public DinamoCookieService(
            IConfiguration configuration,
            DinamoCryptographyService cryptographyService)
        {
            this.configuration = configuration;
            this.security = this.configuration.GetSection("Security").Get<SecurityOptions>();
            this.cryptographyService = cryptographyService;
            this.cookieManager = new ChunkingCookieManager();

            this.key = this.security!.Cookie!.Name!;
            this.options = new Microsoft.AspNetCore.Http.CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddSeconds(30),
                HttpOnly = true,
                Secure = true
            };

        }

        public void AppendResponseCookie(HttpContext context, string? value)
        {
            cookieManager.AppendResponseCookie(context, key, value, options);
        }

        public void DeleteCookie(HttpContext context)
        {
            this.cookieManager.DeleteCookie(context, key, options);
        }

        public string? GetRequestCookie(HttpContext context)
        {
            var encrypted = cookieManager.GetRequestCookie(context, key);
            if (encrypted != null)
            {
                var cookie = cryptographyService.Decrypt(encrypted);
                return cookie;
            }

            return null;

        }
    }
}
