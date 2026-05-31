using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DS.Foundation.Authentication.Configuration
{
    public static class JwtTokenValidation
    {
        public static TokenValidationParameters CreateValidationParameters(JwtAuthenticationOptions options)
        {
            options.Validate();

            return new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
                ValidateIssuer = true,
                ValidIssuer = options.Issuer,
                ValidateAudience = true,
                ValidAudience = options.Audience,
                ValidateLifetime = true,
                ClockSkew = System.TimeSpan.FromSeconds(options.ClockSkewSeconds),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            };
        }
    }
}
