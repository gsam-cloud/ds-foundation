using DS.Foundation.Authentication;
using DS.Foundation.MultiTenancy;
using DS.Foundation.MultiTenancy.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Security.Claims;

namespace DS.Foundation.Test.MultiTenancy
{
    public class MultiTenancyRegistrationTests
    {
        [Fact]
        public void AddMultiTenancy_ResolvesAndNormalizesTheTenantFromTheClaim()
        {
            using var host = new TestHost();
            host.SetUser(new Claim(ClaimTypes.GroupSid, "acme"));

            Assert.Equal("ACME", host.Tenant.TenantCode);
        }

        [Fact]
        public void AddMultiTenancy_PrefersTheUserTokenOverTheClaim()
        {
            using var host = new TestHost(services => services.AddScoped(_ => new UserToken { TenantCode = "contoso" }));
            host.SetUser(new Claim(ClaimTypes.GroupSid, "acme"));

            Assert.Equal("CONTOSO", host.Tenant.TenantCode);
        }

        [Fact]
        public void AddMultiTenancy_AppliesTheConfiguredPattern()
        {
            using var host = new TestHost(configureOptions: options => options.TenantCodePattern = "^T-[0-9]{3}$");
            host.SetUser(new Claim(ClaimTypes.GroupSid, "t-123"));

            Assert.Equal("T-123", host.Tenant.TenantCode);
        }

        [Fact]
        public void TenantCode_ThrowsTenantMissingExceptionWithoutTenant()
        {
            using var host = new TestHost();
            host.SetUser();

            Assert.Throws<TenantMissingException>(() => host.Tenant.TenantCode);
        }

        [Fact]
        public void TenantCode_ThrowsInvalidTenantCodeExceptionForABadFormat()
        {
            using var host = new TestHost();
            host.SetUser(new Claim(ClaimTypes.GroupSid, "bad-code"));

            Assert.Throws<InvalidTenantCodeException>(() => host.Tenant.TenantCode);
        }

        [Fact]
        public void TenantCode_ThrowsInvalidOperationExceptionWithoutAnActiveRequest()
        {
            using var host = new TestHost();
            host.Accessor.HttpContext = null;

            Assert.Throws<InvalidOperationException>(() => host.Tenant.TenantCode);
        }

        private sealed class TestHost : IDisposable
        {
            private readonly ServiceProvider provider;

            public TestHost(
                Action<IServiceCollection> configureServices = null,
                Action<TenantContextOptions> configureOptions = null)
            {
                var services = new ServiceCollection();
                services.AddMultiTenancy(configureOptions);
                configureServices?.Invoke(services);
                provider = services.BuildServiceProvider();
                Scope = provider.CreateScope();
            }

            private IServiceScope Scope { get; }

            public IHttpContextAccessor Accessor => Scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();

            public ITenantContext Tenant => Scope.ServiceProvider.GetRequiredService<ITenantContext>();

            public void SetUser(params Claim[] claims)
            {
                Accessor.HttpContext = new DefaultHttpContext
                {
                    RequestServices = Scope.ServiceProvider,
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")),
                };
            }

            public void Dispose()
            {
                Scope.Dispose();
                provider.Dispose();
            }
        }
    }
}