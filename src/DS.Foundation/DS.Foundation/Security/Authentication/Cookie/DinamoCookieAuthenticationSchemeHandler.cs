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
    public class DinamoCookieAuthenticationSchemeHandler : AuthenticationHandler<DinamoCookieAuthenticationSchemeOptions>
    {
        DinamoCryptographyService cryptographyService;
        public DinamoCookieAuthenticationSchemeHandler(
            DinamoCryptographyService cryptographyService,
            IOptionsMonitor<DinamoCookieAuthenticationSchemeOptions> options,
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
                DinamoCookieAuthenticationDefaults.CookiePrefix);

            if (cookie == null)
            {
                return AuthenticateResult.Fail("Authentication failed, please signin again.");
            }

            var tokenManager = this.Context.RequestServices.GetRequiredService<DinamoTokenService>();
            var token = tokenManager.CreateFromCookie(cookie);

            if (token.Authenticated && token.Verified)
            {
                // If the session is valid, return success:
                var principal = new ClaimsPrincipal(
                    new ClaimsIdentity(DinamoCookieAuthenticationDefaults.AuthenticationScheme));

                var ticket = new AuthenticationTicket(principal, this.Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            else
            {
                // If the token is missing or the session is invalid, return failure:
                return AuthenticateResult.Fail("Authentication failed, please signin again.");
            }


        }
    }
}
