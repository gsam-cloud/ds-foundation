using System;

namespace DS.Foundation.MultiTenancy
{
  /// <summary>
  /// Thrown when the tenant code fails format validation.
  /// </summary>
  public sealed class InvalidTenantCodeException : Exception
  {
    public InvalidTenantCodeException(string tenantCode)
        : base($"Invalid tenant code: '{tenantCode}'.")
    {
      TenantCode = tenantCode ?? "";
    }

    public string TenantCode { get; }
  }
}