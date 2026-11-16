using System;

namespace DS.Foundation.MultiTenancy
{
  /// <summary>
  /// Thrown when <c>ClaimTypes.GroupSid</c> / tenant is missing.
  /// </summary>
  public sealed class TenantMissingException : Exception
  {
    /// <summary>
    /// Initializes the exception with the message used when the request has no tenant.
    /// </summary>
    public TenantMissingException() : base("The request does not include a tenant (GroupSid).")
    {
    }
  }
}