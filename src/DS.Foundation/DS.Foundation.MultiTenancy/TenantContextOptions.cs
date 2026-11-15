namespace DS.Foundation.MultiTenancy
{
  /// <summary>
  /// Options for tenant resolution and validation (Manual §14).
  /// </summary>
  public class TenantContextOptions
  {
    /// <summary>
    /// Regex pattern applied after uppercasing; default matches <c>TENANT</c>, <c>DS01</c>, <c>ACME_CO</c>.
    /// </summary>
    public string TenantCodePattern { get; set; } = "^[A-Z][A-Z0-9_]{0,62}$";
  }
}