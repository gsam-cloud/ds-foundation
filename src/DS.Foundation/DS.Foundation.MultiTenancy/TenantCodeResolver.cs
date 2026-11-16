using System;
using System.Text.RegularExpressions;

namespace DS.Foundation.MultiTenancy
{
    /// <summary>
    /// Normalizes and validates the <c>tenant_code</c> received from the caller.
    /// </summary>
    public static class TenantCodeResolver
    {
        /// <summary>
        /// Trims and uppercases <paramref name="rawTenantCode"/> and validates the result against
        /// <see cref="TenantContextOptions.TenantCodePattern"/>.
        /// </summary>
        /// <param name="rawTenantCode">Tenant code received from the claim, token or caller.</param>
        /// <param name="options">Validation options.</param>
        /// <returns>The tenant code in uppercase.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
        /// <exception cref="TenantMissingException"><paramref name="rawTenantCode"/> is null, empty or whitespace.</exception>
        /// <exception cref="InvalidTenantCodeException">The normalized code does not match the configured pattern.</exception>
        public static string Resolve(string rawTenantCode, TenantContextOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (string.IsNullOrWhiteSpace(rawTenantCode))
            {
                throw new TenantMissingException();
            }

            var normalized = rawTenantCode.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(normalized, options.TenantCodePattern, RegexOptions.CultureInvariant))
            {
                throw new InvalidTenantCodeException(rawTenantCode);
            }

            return normalized;
        }
    }
}
