using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DS;
using DS.Foundation.Extensions;
using DS.Foundation.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security.Cookie
{
    public class DsCookieService : IFoundationService
    {
        IConfiguration configuration;
        IHttpContextAccessor httpContextAccessor; 
        DsIdentityOptions identityOptions;

        string key;
        Microsoft.AspNetCore.Http.CookieOptions cookieOptions;

        public DsCookieService(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            this.configuration = configuration;
            this.httpContextAccessor = httpContextAccessor;
            this.identityOptions = this.configuration.GetSection("DS:Identity").Get<DsIdentityOptions>();


            this.key = this.identityOptions!.CookieName!;
            this.cookieOptions = new Microsoft.AspNetCore.Http.CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddDays(1),
                HttpOnly = true,
                Secure = true,
                IsEssential = true,
                Domain = GetSystemDomain()
            };

        }

        public void AppendResponseCookie(string? value)
        {
            httpContextAccessor.HttpContext.Response.Cookies.Append(key, value, cookieOptions);
        }

        public void DeleteCookie()
        {
            httpContextAccessor.HttpContext.Response.Cookies.Delete(key);
        }

        public string? GetRequestCookie()
        {
            var cookie = httpContextAccessor.HttpContext.Request.Cookies[key];
            return cookie;
        }

        private string GetSystemDomain()
        {
            var arr = httpContextAccessor.HttpContext.Request.Host.Host.Split('.');
            var domain = arr[0];
            if (arr.Length > 1)
            {
                var depth = this.identityOptions.CookieDomainDepth;

                if (!depth.HasValue)
                {
                    depth = arr.Length - 1;
                }

                if (depth < arr.Length)
                {
                    arr = arr.Reverse().Take(depth.Value).Reverse().ToArray();
                }
                
                domain = string.Format(".{0}", String.Join('.', arr));
            }

            return domain;
        }
    }
}
