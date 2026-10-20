using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace DS.Foundation.Authentication.Services
{
    public class JsonWebTokenService : IFoundationService
    {
        private readonly JwtAuthenticationOptions _options;
        private readonly JsonWebTokenHandler _jsonWebTokenHandler = new JsonWebTokenHandler();

        public JsonWebTokenService(IOptions<JwtAuthenticationOptions> options)
        {
            _options = options.Value;
        }

        /// <summary>
        /// Issues a JWT for <paramref name="token"/> with the issuer returned by
        /// <see cref="JwtAuthenticationOptions.GetDefaultIssuer"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">The options are invalid (see <see cref="JwtAuthenticationOptions.Validate"/>).</exception>
        public string CreateJwtFromToken(UserToken token)
        {
            _options.Validate();

            return CreateJwt(token, _options.GetDefaultIssuer());
        }

        /// <summary>
        /// Issues a JWT for <paramref name="token"/> with a specific issuer, for example to issue tokens from an
        /// endpoint whose issuer differs from the default one.
        /// </summary>
        /// <param name="token">The user to write into the token claims.</param>
        /// <param name="issuer">
        /// The value of the <c>iss</c> claim. Must match, exactly (ordinal, case-sensitive, no trimming), one of
        /// <see cref="JwtAuthenticationOptions.GetAcceptedIssuers"/>.
        /// </param>
        /// <exception cref="InvalidOperationException">The options are invalid (see <see cref="JwtAuthenticationOptions.Validate"/>).</exception>
        /// <exception cref="ArgumentException"><paramref name="issuer"/> is null, blank, or not an accepted issuer.</exception>
        /// <example>
        /// <code>
        /// string jwt = jsonWebTokenService.CreateJwtFromToken(userToken, "https://security.example.com");
        /// </code>
        /// </example>
        public string CreateJwtFromToken(UserToken token, string issuer)
        {
            _options.Validate();

            if (string.IsNullOrWhiteSpace(issuer))
            {
                throw new ArgumentException("The issuer is required.", nameof(issuer));
            }

            if (!_options.GetAcceptedIssuers().Contains(issuer, StringComparer.Ordinal))
            {
                throw new ArgumentException(
                    $"The issuer '{issuer}' is not configured in {JwtAuthenticationOptions.SectionName}:{nameof(JwtAuthenticationOptions.Issuer)} " +
                    $"or {JwtAuthenticationOptions.SectionName}:{nameof(JwtAuthenticationOptions.ValidIssuers)}.",
                    nameof(issuer));
            }

            return CreateJwt(token, issuer);
        }

        private string CreateJwt(UserToken token, string issuer)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, token.UserId.ToString()),
                new Claim(ClaimTypes.Name, token.Username),
                new Claim(ClaimTypes.GroupSid, token.TenantCode),
            };

            if (token.Roles != null)
            {
                foreach (var role in token.Roles.Where(role => !string.IsNullOrWhiteSpace(role)))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            if (token.ApplicationRoles != null)
            {
                foreach (var applicationRole in token.ApplicationRoles)
                {
                    claims.Add(new Claim(
                        UserTokenMapper.ApplicationRolesClaimType,
                        JsonSerializer.Serialize(applicationRole),
                        JsonClaimValueTypes.Json));
                }
            }

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = issuer,
                IssuedAt = DateTime.UtcNow,
                Audience = _options.Audience,
                Expires = DateTime.UtcNow.AddMinutes(_options.TokenLifetimeMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
                    SecurityAlgorithms.HmacSha256),
            };

            return _jsonWebTokenHandler.CreateToken(descriptor);
        }

        /// <summary>
        /// Validates <paramref name="jwt"/> (signature, any issuer in <see cref="JwtAuthenticationOptions.GetAcceptedIssuers"/>,
        /// audience, and lifetime) and rebuilds the <see cref="UserToken"/> from its claims.
        /// </summary>
        /// <returns><c>true</c> if the token is valid; otherwise <c>false</c> and <paramref name="userToken"/> is <c>null</c>.</returns>
        /// <exception cref="InvalidOperationException">The options are invalid (see <see cref="JwtAuthenticationOptions.Validate"/>).</exception>
        public bool TryValidateAndCreateUserToken(string jwt, out UserToken userToken)
        {
            userToken = null;

            if (string.IsNullOrWhiteSpace(jwt))
            {
                return false;
            }

            try
            {
                _options.Validate();
                var validationParameters = JwtTokenValidation.CreateValidationParameters(_options);
                var validationResult = _jsonWebTokenHandler.ValidateTokenAsync(jwt, validationParameters).GetAwaiter().GetResult();
                if (!validationResult.IsValid)
                {
                    return false;
                }

                userToken = UserTokenMapper.FromClaimsPrincipal(new ClaimsPrincipal(validationResult.ClaimsIdentity));
                return userToken != null;
            }
            catch (SecurityTokenException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        [Obsolete("Use TryValidateAndCreateUserToken instead.")]
        public UserToken CreateTokenFromJwt(string jwt)
        {
            if (!TryValidateAndCreateUserToken(jwt, out var userToken))
            {
                throw new SecurityTokenValidationException("Invalid JWT.");
            }

            return userToken;
        }
    }
}
