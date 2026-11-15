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
                new Claim(ClaimTypes.NameIdentifier, AuthenticationTestGuids.User7.ToString("D")),
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim(ClaimTypes.GroupSid, "T1"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, "sales"),
                new Claim("ApplicationRoles", "{\"A\":\"CRM\",\"R\":[\"SELLER\"]}", JsonClaimValueTypes.Json),
            }, "Test"));

            var token = UserTokenMapper.FromClaimsPrincipal(principal);

            Assert.Equal(AuthenticationTestGuids.User7, token.UserId);
            Assert.Equal(AuthenticationTestGuids.User7.ToString("D"), token.UserCode);
            Assert.Equal("jdoe", token.Username);
            Assert.Equal("T1", token.TenantCode);
            Assert.Equal(new[] { "admin", "sales" }, token.Roles);
            Assert.Equal("CRM", Assert.Single(token.ApplicationRoles).ApplicationCode);
        }

        [Fact]
        public void FromClaimsPrincipal_UsesDefaultsForMissingClaims()
        {
            var token = UserTokenMapper.FromClaimsPrincipal(new ClaimsPrincipal(new ClaimsIdentity(Array.Empty<Claim>(), "Test")));

            Assert.Equal(Guid.Empty, token.UserId);
            Assert.Equal("", token.UserCode);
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
                new Claim(ClaimTypes.NameIdentifier, AuthenticationTestGuids.User7.ToString("D")),
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim(ClaimTypes.GroupSid, "T1"),
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, "sales"),
                new Claim("ApplicationRoles", "{\"A\":\"CRM\",\"R\":[\"SELLER\"]}", JsonClaimValueTypes.Json),
            });

            var token = UserTokenMapper.FromJsonWebToken(new JsonWebToken(jwt));

            Assert.Equal(AuthenticationTestGuids.User7, token.UserId);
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

            Assert.Equal(Guid.Empty, token.UserId);
            Assert.Equal("", token.UserCode);
            Assert.Equal("", token.Username);
            Assert.Equal("", token.TenantCode);
            Assert.Empty(token.Roles);
            Assert.Empty(token.ApplicationRoles);
        }

        private static UserToken CreateUserToken() => new UserToken
        {
            UserId = AuthenticationTestGuids.User42,
            Username = "jdoe",
            TenantCode = "T1",
            Roles = new List<string> { "admin", "ventas" },
            ApplicationRoles = new List<UserApplicationRole>
            {
                new UserApplicationRole { ApplicationCode = "COM", Roles = new List<string> { "COMPRADOR", "APROBADOR" } },
                new UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "SELLER" } },
            },
        };

        private static ClaimsPrincipal ToPrincipal(UserToken token) =>
            new ClaimsPrincipal(new ClaimsIdentity(UserTokenMapper.ToClaims(token), "test"));

        [Fact]
        public void ApplicationRolesClaimType_KeepsItsValue()
        {
            Assert.Equal("ApplicationRoles", UserTokenMapper.ApplicationRolesClaimType);
        }

        [Fact]
        public void ToClaims_WritesTheJwtClaimsInOrder()
        {
            var claims = UserTokenMapper.ToClaims(CreateUserToken());

            Assert.Equal(new[]
            {
                (ClaimTypes.NameIdentifier, AuthenticationTestGuids.User42.ToString("D"), ClaimValueTypes.String),
                (ClaimTypes.Name, "jdoe", ClaimValueTypes.String),
                (ClaimTypes.GroupSid, "T1", ClaimValueTypes.String),
                (ClaimTypes.Role, "admin", ClaimValueTypes.String),
                (ClaimTypes.Role, "ventas", ClaimValueTypes.String),
                (UserTokenMapper.ApplicationRolesClaimType, "{\"A\":\"COM\",\"R\":[\"COMPRADOR\",\"APROBADOR\"]}", JsonClaimValueTypes.Json),
                (UserTokenMapper.ApplicationRolesClaimType, "{\"A\":\"CRM\",\"R\":[\"SELLER\"]}", JsonClaimValueTypes.Json),
            }, claims.Select(claim => (claim.Type, claim.Value, claim.ValueType)));
        }

        [Fact]
        public void ToClaims_RoundTripsThroughFromClaimsPrincipal()
        {
            var token = UserTokenMapper.FromClaimsPrincipal(ToPrincipal(CreateUserToken()));

            Assert.Equal(AuthenticationTestGuids.User42, token.UserId);
            Assert.Equal(AuthenticationTestGuids.User42.ToString("D"), token.UserCode);
            Assert.Equal("jdoe", token.Username);
            Assert.Equal("T1", token.TenantCode);
            Assert.Equal(new[] { "admin", "ventas" }, token.Roles);
            Assert.Collection(token.ApplicationRoles,
                com =>
                {
                    Assert.Equal("COM", com.ApplicationCode);
                    Assert.Equal(new[] { "COMPRADOR", "APROBADOR" }, com.Roles);
                },
                crm =>
                {
                    Assert.Equal("CRM", crm.ApplicationCode);
                    Assert.Equal(new[] { "SELLER" }, crm.Roles);
                });
        }

        [Fact]
        public void ToClaims_WorksWithUserHelper()
        {
            var helper = new UserHelper(ToPrincipal(CreateUserToken()));

            Assert.Equal(new[] { "COMPRADOR", "APROBADOR" }, helper.GetApplicationRoles("COM"));
            Assert.Equal(new[] { "COMPRADOR", "APROBADOR" }, helper.GetApplicationRoles("com"));
            Assert.Empty(helper.GetApplicationRoles("ERP"));
            Assert.Equal(new[] { "admin", "ventas" }, helper.Roles);
            Assert.True(helper.IsInRole("ventas"));
            Assert.Equal(AuthenticationTestGuids.User42, helper.UserId);
        }

        [Fact]
        public void ToClaims_AcceptsNullRolesAndApplicationRoles()
        {
            var token = CreateUserToken();
            token.Roles = null;
            token.ApplicationRoles = null;

            var claims = UserTokenMapper.ToClaims(token);

            Assert.Equal(new[] { ClaimTypes.NameIdentifier, ClaimTypes.Name, ClaimTypes.GroupSid }, claims.Select(claim => claim.Type));
            var roundTrip = UserTokenMapper.FromClaimsPrincipal(ToPrincipal(token));
            Assert.Empty(roundTrip.Roles);
            Assert.Empty(roundTrip.ApplicationRoles);
        }

        [Fact]
        public void ToClaims_SkipsBlankRolesAndNullApplicationRoles()
        {
            var token = CreateUserToken();
            token.Roles = new List<string> { "", " ", null };
            token.ApplicationRoles = new List<UserApplicationRole> { null };

            var claims = UserTokenMapper.ToClaims(token);

            Assert.DoesNotContain(claims, claim => claim.Type == ClaimTypes.Role);
            Assert.DoesNotContain(claims, claim => claim.Type == UserTokenMapper.ApplicationRolesClaimType);
        }

        [Fact]
        public void ToClaims_TrimsAndDeduplicatesRoles()
        {
            var token = CreateUserToken();
            token.Roles = new List<string> { "admin", " admin ", "ADMIN", "ventas", "ventas" };

            var roles = UserTokenMapper.ToClaims(token).Where(claim => claim.Type == ClaimTypes.Role).Select(claim => claim.Value);

            Assert.Equal(new[] { "admin", "ventas" }, roles);
        }

        [Fact]
        public void ToClaims_MergesRepeatedApplicationsWhenRead()
        {
            var token = CreateUserToken();
            token.ApplicationRoles = new List<UserApplicationRole>
            {
                new UserApplicationRole { ApplicationCode = "COM", Roles = new List<string> { "COMPRADOR" } },
                new UserApplicationRole { ApplicationCode = "com", Roles = new List<string> { "comprador", "APROBADOR" } },
            };

            var claims = UserTokenMapper.ToClaims(token);
            var roundTrip = UserTokenMapper.FromClaimsPrincipal(ToPrincipal(token));

            Assert.Equal(2, claims.Count(claim => claim.Type == UserTokenMapper.ApplicationRolesClaimType));
            var applicationRole = Assert.Single(roundTrip.ApplicationRoles);
            Assert.Equal("COM", applicationRole.ApplicationCode);
            Assert.Equal(new[] { "COMPRADOR", "APROBADOR" }, applicationRole.Roles);
            Assert.Equal(new[] { "COMPRADOR", "APROBADOR" }, new UserHelper(ToPrincipal(token)).GetApplicationRoles("Com"));
        }

        [Fact]
        public void ToClaims_WritesEmptyStringsForNullUsernameAndTenant()
        {
            var token = CreateUserToken();
            token.Username = null;
            token.TenantCode = null;

            var claims = UserTokenMapper.ToClaims(token);

            Assert.Equal("", claims.Single(claim => claim.Type == ClaimTypes.Name).Value);
            Assert.Equal("", claims.Single(claim => claim.Type == ClaimTypes.GroupSid).Value);
        }

        [Fact]
        public void ToClaims_ThrowsForNullToken()
        {
            Assert.Equal("token", Assert.Throws<ArgumentNullException>(() => UserTokenMapper.ToClaims(null)).ParamName);
        }

        [Fact]
        public void ToClaimsPrincipal_CreatesAnAuthenticatedPrincipal()
        {
            var principal = UserTokenMapper.ToClaimsPrincipal(CreateUserToken(), "Cookies");

            Assert.True(principal.Identity.IsAuthenticated);
            Assert.Equal("Cookies", principal.Identity.AuthenticationType);
            Assert.Equal("jdoe", principal.Identity.Name);
            Assert.True(principal.IsInRole("admin"));
            Assert.Equal("jdoe", UserTokenMapper.FromClaimsPrincipal(principal).Username);
            Assert.Equal(new[] { "SELLER" }, new UserHelper(principal).GetApplicationRoles("CRM"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void ToClaimsPrincipal_RejectsBlankAuthenticationType(string authenticationType)
        {
            Assert.Equal("authenticationType",
                Assert.Throws<ArgumentException>(() => UserTokenMapper.ToClaimsPrincipal(CreateUserToken(), authenticationType)).ParamName);
        }

        [Fact]
        public void ToClaimsPrincipal_ThrowsForNullToken()
        {
            Assert.Equal("token", Assert.Throws<ArgumentNullException>(() => UserTokenMapper.ToClaimsPrincipal(null, "Cookies")).ParamName);
        }
    }
}
