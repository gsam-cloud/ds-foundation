using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Authentication.Configuration
{
    public class JwtAuthenticationOptions
    {
        public const string SectionName = "System:Authentication:Jwt";

        /// <summary>
        /// Issuer used to issue tokens and accepted when validating them
        /// (key <c>System:Authentication:Jwt:Issuer</c>). Optional when <see cref="ValidIssuers"/> has at least
        /// one non-empty entry; see <see cref="GetAcceptedIssuers"/> and <see cref="GetDefaultIssuer"/>.
        /// </summary>
        public string Issuer { get; set; } = "";

        /// <summary>
        /// Additional issuers accepted when validating tokens (keys <c>System:Authentication:Jwt:ValidIssuers:0</c>,
        /// <c>:1</c>, ...; environment variables <c>System__Authentication__Jwt__ValidIssuers__0</c>, ...).
        /// Empty by default. Null or blank entries are ignored.
        /// </summary>
        /// <remarks>
        /// Versions before 8.4.1 ignore this list and require <see cref="Issuer"/>.
        /// </remarks>
        public List<string> ValidIssuers { get; set; } = new List<string>();

        public string Audience { get; set; } = "";

        public string SecretKey { get; set; } = "";

        public int TokenLifetimeMinutes { get; set; } = 60;

        public int ClockSkewSeconds { get; set; } = 30;

        public bool RequireHttpsMetadata { get; set; } = true;

        /// <summary>
        /// Returns the issuers accepted when validating tokens: <see cref="Issuer"/> (if not blank) followed by the
        /// entries of <see cref="ValidIssuers"/> in configuration order. Values are trimmed, blank values are skipped,
        /// and duplicates are removed using ordinal (case-sensitive) comparison, the same comparison IdentityModel
        /// uses to match the <c>iss</c> claim.
        /// </summary>
        /// <returns>A new list on every call; empty when no issuer is configured.</returns>
        public IReadOnlyList<string> GetAcceptedIssuers()
        {
            var accepted = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            void Add(string issuer)
            {
                if (string.IsNullOrWhiteSpace(issuer))
                {
                    return;
                }

                var trimmed = issuer.Trim();
                if (seen.Add(trimmed))
                {
                    accepted.Add(trimmed);
                }
            }

            Add(Issuer);

            if (ValidIssuers != null)
            {
                foreach (var issuer in ValidIssuers)
                {
                    Add(issuer);
                }
            }

            return accepted;
        }

        /// <summary>
        /// Returns the issuer written to the <c>iss</c> claim of tokens issued without an explicit issuer:
        /// <see cref="Issuer"/> (trimmed) if it has a value; otherwise the first non-blank entry of
        /// <see cref="ValidIssuers"/>.
        /// </summary>
        /// <returns>The default issuer, or <c>null</c> when no issuer is configured.</returns>
        public string GetDefaultIssuer()
        {
            var accepted = GetAcceptedIssuers();
            return accepted.Count > 0 ? accepted[0] : null;
        }

        /// <summary>
        /// Checks that the options can issue and validate tokens.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Neither <see cref="Issuer"/> nor <see cref="ValidIssuers"/> has a value, <see cref="Audience"/> or
        /// <see cref="SecretKey"/> is blank, or <see cref="SecretKey"/> is shorter than 32 bytes in UTF-8.
        /// </exception>
        public void Validate()
        {
            if (GetAcceptedIssuers().Count == 0)
            {
                throw new InvalidOperationException(
                    $"{SectionName}:{nameof(Issuer)} or {SectionName}:{nameof(ValidIssuers)} is required.");
            }

            if (string.IsNullOrWhiteSpace(Audience))
            {
                throw new InvalidOperationException($"{SectionName}:{nameof(Audience)} is required.");
            }

            if (string.IsNullOrWhiteSpace(SecretKey))
            {
                throw new InvalidOperationException($"{SectionName}:{nameof(SecretKey)} is required.");
            }

            if (Encoding.UTF8.GetByteCount(SecretKey) < 32)
            {
                throw new InvalidOperationException($"{SectionName}:{nameof(SecretKey)} must be at least 32 bytes.");
            }
        }
    }
}
