using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DS.Foundation.Authentication.Configuration
{
    public static class JwtTokenValidation
    {
        /// <summary>
        /// Creates the parameters used to validate tokens: HMAC-SHA256 signature with <see cref="JwtAuthenticationOptions.SecretKey"/>,
        /// issuer in <see cref="JwtAuthenticationOptions.GetAcceptedIssuers"/>, audience, and lifetime with
        /// <see cref="JwtAuthenticationOptions.ClockSkewSeconds"/>.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">The options are invalid (see <see cref="JwtAuthenticationOptions.Validate"/>).</exception>
        public static TokenValidationParameters CreateValidationParameters(JwtAuthenticationOptions options)
        {
            options.Validate();

            return new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
                ValidateIssuer = true,
                ValidIssuers = options.GetAcceptedIssuers(),
                ValidateAudience = true,
                ValidAudience = options.Audience,
                ValidateLifetime = true,
                ClockSkew = System.TimeSpan.FromSeconds(options.ClockSkewSeconds),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            };
        }
    }
}
