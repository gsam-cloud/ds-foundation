using DS.Foundation.MultiTenancy;

namespace DS.Foundation.Test.MultiTenancy
{
    public class TenantCodeResolverTests
    {
        [Fact]
        public void Resolve_NormalizesToUppercase()
        {
            var code = TenantCodeResolver.Resolve("acme", new TenantContextOptions());

            Assert.Equal("ACME", code);
        }

        [Fact]
        public void Resolve_ThrowsWhenTenantMissing()
        {
            Assert.Throws<TenantMissingException>(() => TenantCodeResolver.Resolve("  ", new TenantContextOptions()));
        }

        [Fact]
        public void Resolve_ThrowsWhenInvalidFormat()
        {
            Assert.Throws<InvalidTenantCodeException>(() => TenantCodeResolver.Resolve("bad-code", new TenantContextOptions()));
        }
    }
}