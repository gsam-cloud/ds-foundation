using System;

namespace DS.Foundation.MultiTenancy
{
  /// <summary>
  /// Thrown when <c>ClaimTypes.GroupSid</c> / tenant is missing.
  /// </summary>
  public sealed class TenantMissingException : Exception
  {
    public TenantMissingException() : base("The request does not include a tenant (GroupSid).")
    {
    }
  }
}