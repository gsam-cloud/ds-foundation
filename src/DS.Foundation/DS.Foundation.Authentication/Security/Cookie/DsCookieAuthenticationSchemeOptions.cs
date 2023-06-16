using Microsoft.AspNetCore.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security.Cookie
{
    public class DsCookieAuthenticationSchemeOptions : AuthenticationSchemeOptions
    {
        public string? SignInBaseUrl { get; set; }
        public string? CookieName { get; set; }
    }
}
