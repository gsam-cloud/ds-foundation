using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Authentication.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace DS.Foundation.Test.AuthenticationTests
{
    internal static class JwtTestSupport
    {
        public const string Issuer = "test-issuer";
        public const string Audience = "test-audience";
        public const string SecretKey = "0123456789abcdef0123456789abcdef";

        public static JwtAuthenticationOptions CreateOptions() => new JwtAuthenticationOptions
        {
            Issuer = Issuer,
            Audience = Audience,
            SecretKey = SecretKey,
            TokenLifetimeMinutes = 60,
            ClockSkewSeconds = 0,
        };

        public static JwtAuthenticationOptions CreateOptions(string issuer, params string[] validIssuers)
        {
            var options = CreateOptions();
            options.Issuer = issuer;
            options.ValidIssuers = validIssuers.ToList();
            return options;
        }

        public static JsonWebTokenService CreateService(JwtAuthenticationOptions options = null) =>
            new JsonWebTokenService(Options.Create(options ?? CreateOptions()));

        public static string CreateJwt(
            IEnumerable<Claim> claims,
            string issuer = Issuer,
            string audience = Audience,
            string secretKey = SecretKey,
            DateTime? expires = null)
        {
            return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = issuer,
                Audience = audience,
                Expires = expires ?? DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    SecurityAlgorithms.HmacSha256),
            });
        }
    }
}
