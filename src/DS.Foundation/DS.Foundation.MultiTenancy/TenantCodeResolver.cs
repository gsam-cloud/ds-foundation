using System;
using System.Text.RegularExpressions;

namespace DS.Foundation.MultiTenancy
{
  public static class TenantCodeResolver
  {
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