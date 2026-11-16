using Microsoft.Extensions.DependencyInjection;
using System;

namespace DS.Foundation.MultiTenancy.AspNetCore
{
  /// <summary>
  /// Registration extensions for tenant resolution in ASP.NET Core applications.
  /// </summary>
  public static class MultiTenancyServiceCollectionExtensions
  {
    /// <summary>
    /// Registers <see cref="ITenantContext"/> resolved from <c>ClaimTypes.GroupSid</c> / <see cref="Authentication.UserToken"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional callback to configure <see cref="TenantContextOptions"/>; null uses the defaults.</param>
    /// <returns>The same <paramref name="services"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="services"/> is null.</exception>
    public static IServiceCollection AddMultiTenancy(this IServiceCollection services, Action<TenantContextOptions> configure)
    {
      if (services == null)
      {
        throw new ArgumentNullException(nameof(services));
      }

      services.AddOptions<TenantContextOptions>();
      if (configure != null)
      {
        services.Configure(configure);
      }

      services.AddHttpContextAccessor();
      services.AddScoped<ITenantContext, HttpTenantContext>();
      return services;
    }
  }
}