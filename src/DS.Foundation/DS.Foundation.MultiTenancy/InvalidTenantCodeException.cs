using System;

namespace DS.Foundation.MultiTenancy
{
  /// <summary>
  /// Thrown when the tenant code fails format validation.
  /// </summary>
  public sealed class InvalidTenantCodeException : Exception
  {
    /// <summary>
    /// Initializes the exception for a tenant code that failed format validation.
    /// </summary>
    /// <param name="tenantCode">The tenant code as received, before normalization.</param>
    public InvalidTenantCodeException(string tenantCode)
        : base($"Invalid tenant code: '{tenantCode}'.")
    {
      TenantCode = tenantCode ?? "";
    }

    /// <summary>
    /// Gets the tenant code as received, before normalization.
    /// </summary>
    public string TenantCode { get; }
  }
}