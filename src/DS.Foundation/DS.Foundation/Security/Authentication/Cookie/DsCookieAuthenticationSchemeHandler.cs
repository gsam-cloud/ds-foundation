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

namespace DS.Foundation.Security.Authentication.Cookie
{
    /// <summary>
    /// 
    /// </summary>
    /// <see cref="https://blog.contrini.it/aspnet-core-authentication-schemes/"/>
    public class DsCookieAuthenticationSchemeHandler : AuthenticationHandler<DsCookieAuthenticationSchemeOptions>
    {
        DsCryptographyService cryptographyService;
        public DsCookieAuthenticationSchemeHandler(
            DsCryptographyService cryptographyService,
            IOptionsMonitor<DsCookieAuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock) : base(options, logger, encoder, clock)
        {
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
            // Read the token from request headers/cookies
            // Check that it's a valid session, depending on your implementation
            var cookieManager = new Microsoft.AspNetCore.Authentication.Cookies.ChunkingCookieManager();
            var cookie = cookieManager.GetRequestCookie(
                this.Context,
                this.Options.Cookie.Name!);

            if (cookie == null)
            {
                Logger.LogInformation("Cookie with key {0} not found!", this.Options.Cookie.Name);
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
            var principal = new ClaimsPrincipal(
                new ClaimsIdentity(DsCookieAuthenticationDefaults.AuthenticationScheme));

            var ticket = new AuthenticationTicket(principal, this.Scheme.Name);

            return AuthenticateResult.Success(ticket);

        }
    }
}
