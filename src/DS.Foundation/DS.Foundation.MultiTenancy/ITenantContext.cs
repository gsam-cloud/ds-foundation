namespace DS.Foundation.MultiTenancy
{
    /// <summary>
    /// Resolves the current <c>tenant_code</c> for the request scope.
    /// </summary>
    public interface ITenantContext
    {
        /// <summary>
        /// Normalized tenant code (uppercase).
        /// </summary>
        string TenantCode { get; }
    }
}