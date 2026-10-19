using DS.Foundation.Authentication;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace DS.Foundation.Test.AuthenticationTests
{
    public class UserTokenMapperTests
    {
        [Fact]
        public void FromClaimsPrincipal_ReturnsNullForMissingOrAnonymousPrincipal()
        {
            Assert.Null(UserTokenMapper.FromClaimsPrincipal(null));
            Assert.Null(UserTokenMapper.FromClaimsPrincipal(new ClaimsPrincipal()));
            Assert.Null(UserTokenMapper.FromClaimsPrincipal(new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "jdoe") }))));
        }

        [Fact]
        public void FromClaimsPrincipal_MapsAllClaims()
        {
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "7"),
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim(ClaimTypes.GroupSid, "T1"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, "sales"),
                new Claim("ApplicationRoles", "{\"A\":\"CRM\",\"R\":[\"SELLER\"]}", JsonClaimValueTypes.Json),
            }, "Test"));

            var token = UserTokenMapper.FromClaimsPrincipal(principal);

            Assert.Equal(7, token.UserId);
            Assert.Equal("7", token.UserCode);
            Assert.Equal("jdoe", token.Username);
            Assert.Equal("T1", token.TenantCode);
            Assert.Equal(new[] { "admin", "sales" }, token.Roles);
            Assert.Equal("CRM", Assert.Single(token.ApplicationRoles).ApplicationCode);
        }

        [Fact]
        public void FromClaimsPrincipal_UsesDefaultsForMissingClaims()
        {
            var token = UserTokenMapper.FromClaimsPrincipal(new ClaimsPrincipal(new ClaimsIdentity(Array.Empty<Claim>(), "Test")));

            Assert.Equal(0, token.UserId);
            Assert.Equal("0", token.UserCode);
            Assert.Equal("", token.Username);
            Assert.Equal("", token.TenantCode);
            Assert.Empty(token.Roles);
            Assert.Empty(token.ApplicationRoles);
        }

        [Fact]
        public void FromJsonWebToken_ReturnsNullForNullToken()
        {
            Assert.Null(UserTokenMapper.FromJsonWebToken(null));
        }

        [Fact]
        public void FromJsonWebToken_MapsAllClaims()
        {
            var jwt = JwtTestSupport.CreateJwt(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "7"),
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim(ClaimTypes.GroupSid, "T1"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, "sales"),
                new Claim("ApplicationRoles", "{\"A\":\"CRM\",\"R\":[\"SELLER\"]}", JsonClaimValueTypes.Json),
            });

            var token = UserTokenMapper.FromJsonWebToken(new JsonWebToken(jwt));

            Assert.Equal(7, token.UserId);
            Assert.Equal("jdoe", token.Username);
            Assert.Equal("T1", token.TenantCode);
            Assert.Equal(new[] { "admin", "sales" }, token.Roles);
            Assert.Equal(new[] { "SELLER" }, Assert.Single(token.ApplicationRoles).Roles);
        }

        [Fact]
        public void FromJsonWebToken_UsesDefaultsForMissingClaims()
        {
            var jwt = JwtTestSupport.CreateJwt(Array.Empty<Claim>());

            var token = UserTokenMapper.FromJsonWebToken(new JsonWebToken(jwt));

            Assert.Equal(0, token.UserId);
            Assert.Equal("0", token.UserCode);
            Assert.Equal("", token.Username);
            Assert.Equal("", token.TenantCode);
            Assert.Empty(token.Roles);
            Assert.Empty(token.ApplicationRoles);
        }
    }
}
