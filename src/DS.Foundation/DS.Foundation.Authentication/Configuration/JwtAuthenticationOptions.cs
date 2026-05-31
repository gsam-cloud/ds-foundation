using System;
using System.Text;

namespace DS.Foundation.Authentication.Configuration
{
    public class JwtAuthenticationOptions
    {
        public const string SectionName = "Authentication:Jwt";

        public string Issuer { get; set; } = "";

        public string Audience { get; set; } = "";

        public string SecretKey { get; set; } = "";

        public int TokenLifetimeMinutes { get; set; } = 60;

        public int ClockSkewSeconds { get; set; } = 30;

        public bool RequireHttpsMetadata { get; set; } = true;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Issuer))
            {
                throw new InvalidOperationException($"Authentication:Jwt:{nameof(Issuer)} is required.");
            }

            if (string.IsNullOrWhiteSpace(Audience))
            {
                throw new InvalidOperationException($"Authentication:Jwt:{nameof(Audience)} is required.");
            }

            if (string.IsNullOrWhiteSpace(SecretKey))
            {
                throw new InvalidOperationException($"Authentication:Jwt:{nameof(SecretKey)} is required.");
            }

            if (Encoding.UTF8.GetByteCount(SecretKey) < 32)
            {
                throw new InvalidOperationException($"Authentication:Jwt:{nameof(SecretKey)} must be at least 32 bytes.");
            }
        }
    }
}
