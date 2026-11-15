using Microsoft.Extensions.DependencyInjection;
using System;

namespace DS.Foundation.MultiTenancy.AspNetCore
{
  public static class MultiTenancyServiceCollectionExtensions
  {
    /// <summary>
    /// Registers <see cref="ITenantContext"/> resolved from <c>ClaimTypes.GroupSid</c> / <see cref="Authentication.UserToken"/>.
    /// </summary>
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