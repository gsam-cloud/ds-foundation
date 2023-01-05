using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DS;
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
    public class DsCookieService : IFoundationService
    {
        DsCryptographyService cryptographyService;
        IConfiguration configuration;
        IHttpContextAccessor httpContextAccessor; 
        DsIdentityOptions identityOptions;
        ICookieManager cookieManager;

        string key;
        Microsoft.AspNetCore.Http.CookieOptions options;

        public DsCookieService(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            DsCryptographyService cryptographyService)
        {
            this.configuration = configuration;
            this.httpContextAccessor = httpContextAccessor;
            this.identityOptions = this.configuration.GetSection("DS:Identity").Get<DsIdentityOptions>();
            this.cryptographyService = cryptographyService;
            this.cookieManager = new ChunkingCookieManager();

            var arr = httpContextAccessor.HttpContext.Request.Host.Value.Split('.');
            var systemDomain = arr[0];
            if (arr.Length > 1)
            {
                arr = arr.Reverse().Take(arr.Length - 1).Reverse().ToArray();
                systemDomain = string.Format(".{0}", String.Join('.', arr));
            }

            this.key = this.identityOptions!.CookieName!;
            this.options = new Microsoft.AspNetCore.Http.CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                HttpOnly = true,
                Secure = true,
                //IsEssential = true,
                Domain = systemDomain
            };

        }

        public void AppendResponseCookie(string? value)
        {
            cookieManager.AppendResponseCookie(httpContextAccessor.HttpContext, key, value, options);
        }

        public void DeleteCookie()
        {
            this.cookieManager.DeleteCookie(httpContextAccessor.HttpContext, key, options);
        }

        public string? GetRequestCookie()
        {
            var encrypted = cookieManager.GetRequestCookie(httpContextAccessor.HttpContext, key);
            if (encrypted != null)
            {
                var cookie = cryptographyService.Decrypt(encrypted);
                return cookie;
            }

            return null;

        }
    }
}
