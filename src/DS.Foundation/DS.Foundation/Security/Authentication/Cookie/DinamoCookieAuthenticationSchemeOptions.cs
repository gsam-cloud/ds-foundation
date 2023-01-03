using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security.Authentication.Cookie
{
    public class DinamoCookieAuthenticationSchemeOptions : CookieAuthenticationOptions
    {
        public string? SignInBaseUrl { get; set; }
    }
}
