using DS.Foundation.Authentication.Security.Token;
using DS.Foundation.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security.Cookie
{
    /// <summary>
    /// 
    /// </summary>
    /// <see cref="https://blog.contrini.it/aspnet-core-authentication-schemes/"/>
    public class DsCookieAuthenticationSchemeHandler : AuthenticationHandler<DsCookieAuthenticationSchemeOptions>
    {
        DsCookieService dsCookieService;
        DsCryptographyService cryptographyService;

        public DsCookieAuthenticationSchemeHandler(
            DsCookieService dsCookieService,
            DsCryptographyService cryptographyService,
            IOptionsMonitor<DsCookieAuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock) : base(options, logger, encoder, clock)
        {
            this.dsCookieService = dsCookieService; 
            this.cryptographyService = cryptographyService;
        }

        protected override Task InitializeHandlerAsync()
        {
            return base.InitializeHandlerAsync();
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {

            var return_url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
            var encrypted_return_url = this.cryptographyService.Encrypt(return_url);
            var signin_base_url = Options.SignInBaseUrl;
            var signin_url = signin_base_url + @"?r=" + this.UrlEncoder.Encode(encrypted_return_url);

            Logger.LogDebug("Redirect for signin: {0}", signin_url);
            Response.Redirect(signin_url);
            return Task.CompletedTask;
        }

        protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
        {
            return base.HandleForbiddenAsync(properties);
        }

        protected override string? ResolveTarget(string? scheme)
        {
            return base.ResolveTarget(scheme);
        }

        protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
        {

            var cookie = this.dsCookieService.GetRequestCookie();
            if (cookie == null)
            {
                Logger.LogInformation("Cookie with key {0} not found!", this.Options.CookieName);
                return AuthenticateResult.Fail("Authentication failed, please signin again.");
            }

            var tokenService = this.Context.RequestServices.GetRequiredService<DsTokenService>();
            var token = tokenService.CreateFromCookie(cookie);

            if (!token.Verified)
            {
                Logger.LogInformation("Token not verified");
                return AuthenticateResult.Fail("Authentication failed, please signin again.");
            }

            if (!token.Authenticated)
            {
                Logger.LogInformation("Token not authenticated");
                return AuthenticateResult.Fail("Authentication failed, please signin again.");
            }

            // If the session is valid, return success:
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, token.UserCode));
            claims.Add(new Claim(ClaimTypes.Role, token.RoleCode));
            var identity = new ClaimsIdentity(claims, DsCookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principal, this.Scheme.Name);

            return AuthenticateResult.Success(ticket);

        }
    }
}
