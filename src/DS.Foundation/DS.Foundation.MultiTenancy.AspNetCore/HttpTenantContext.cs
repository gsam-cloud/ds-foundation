using DS.Foundation.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Security.Claims;

namespace DS.Foundation.MultiTenancy.AspNetCore
{
  internal sealed class HttpTenantContext : ITenantContext
  {
    readonly IHttpContextAccessor httpContextAccessor;
    readonly IOptions<TenantContextOptions> options;

    public HttpTenantContext(IHttpContextAccessor httpContextAccessor, IOptions<TenantContextOptions> options)
    {
      this.httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
      this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public string TenantCode
    {
      get
      {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
          throw new InvalidOperationException("There is no active HTTP request.");
        }

        var raw = ResolveRawTenantCode(httpContext);
        return TenantCodeResolver.Resolve(raw, options.Value);
      }
    }

    static string ResolveRawTenantCode(HttpContext httpContext)
    {
      if (httpContext.RequestServices != null)
      {
        var userToken = httpContext.RequestServices.GetService(typeof(UserToken)) as UserToken;
        if (!string.IsNullOrWhiteSpace(userToken?.TenantCode))
        {
          return userToken.TenantCode;
        }
      }

      return httpContext.User?.FindFirst(ClaimTypes.GroupSid)?.Value;
    }
  }
}