using DS.Foundation.Authentication;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace DS.Foundation.Test.AuthenticationTests
{
    public class JsonWebTokenServiceTests
    {
        private static UserToken CreateUserToken() => new UserToken
        {
            UserId = AuthenticationTestGuids.User42,
            Username = "jdoe",
            TenantCode = "T1",
            Roles = new List<string> { "admin" },
        };

        [Fact]
        public void CreateJwtFromToken_SetsIssuerAudienceAndLifetime()
        {
            var options = JwtTestSupport.CreateOptions();
            options.TokenLifetimeMinutes = 10;
            var before = DateTime.UtcNow.AddSeconds(-1);

            var jwt = new JsonWebToken(JwtTestSupport.CreateService(options).CreateJwtFromToken(CreateUserToken()));

            Assert.Equal(JwtTestSupport.Issuer, jwt.Issuer);
            Assert.Equal(new[] { JwtTestSupport.Audience }, jwt.Audiences);
            Assert.Equal(SecurityAlgorithms.HmacSha256, jwt.Alg);
            Assert.True(jwt.IssuedAt >= before.AddSeconds(-1));
            Assert.InRange(jwt.ValidTo - jwt.IssuedAt, TimeSpan.FromMinutes(10).Subtract(TimeSpan.FromSeconds(1)), TimeSpan.FromMinutes(10).Add(TimeSpan.FromSeconds(1)));
        }

        [Fact]
        public void CreateJwtFromToken_WritesUserClaims()
        {
            var jwt = new JsonWebToken(JwtTestSupport.CreateService().CreateJwtFromToken(CreateUserToken()));

            Assert.Equal(AuthenticationTestGuids.User42.ToString("D"), jwt.GetClaim(ClaimTypes.NameIdentifier).Value);
            Assert.Equal("jdoe", jwt.GetClaim(ClaimTypes.Name).Value);
            Assert.Equal("T1", jwt.GetClaim(ClaimTypes.GroupSid).Value);
            Assert.Equal("admin", jwt.GetClaim(ClaimTypes.Role).Value);
        }

        [Fact]
        public void CreateJwtFromToken_SkipsBlankRolesAndOmitsEmptyCollections()
        {
            var token = CreateUserToken();
            token.Roles = new List<string> { "", " ", null };
            token.ApplicationRoles = new List<UserApplicationRole>();

            var jwt = new JsonWebToken(JwtTestSupport.CreateService().CreateJwtFromToken(token));

            Assert.DoesNotContain(jwt.Claims, claim => claim.Type == ClaimTypes.Role);
            Assert.DoesNotContain(jwt.Claims, claim => claim.Type == "ApplicationRoles");
        }

        [Fact]
        public void CreateJwtFromToken_AcceptsNullRoleCollections()
        {
            var token = CreateUserToken();
            token.Roles = null;
            token.ApplicationRoles = null;

            var validated = JwtTestSupport.CreateService().TryValidateAndCreateUserToken(
                JwtTestSupport.CreateService().CreateJwtFromToken(token), out var result);

            Assert.True(validated);
            Assert.Empty(result.Roles);
            Assert.Empty(result.ApplicationRoles);
        }

        [Fact]
        public void CreateJwtFromToken_WithInvalidOptions_Throws()
        {
            var options = JwtTestSupport.CreateOptions();
            options.SecretKey = "short";

            Assert.Throws<InvalidOperationException>(() => JwtTestSupport.CreateService(options).CreateJwtFromToken(CreateUserToken()));
        }

        [Fact]
        public void TryValidateAndCreateUserToken_RoundTripsTheUserToken()
        {
            var service = JwtTestSupport.CreateService();

            var validated = service.TryValidateAndCreateUserToken(service.CreateJwtFromToken(CreateUserToken()), out var token);

            Assert.True(validated);
            Assert.Equal(AuthenticationTestGuids.User42, token.UserId);
            Assert.Equal(AuthenticationTestGuids.User42.ToString("D"), token.UserCode);
            Assert.Equal("jdoe", token.Username);
            Assert.Equal("T1", token.TenantCode);
            Assert.Equal(new[] { "admin" }, token.Roles);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not-a-jwt")]
        public void TryValidateAndCreateUserToken_RejectsEmptyOrMalformedTokens(string jwt)
        {
            var validated = JwtTestSupport.CreateService().TryValidateAndCreateUserToken(jwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Theory]
        [InlineData("other-issuer", JwtTestSupport.Audience, JwtTestSupport.SecretKey)]
        [InlineData(JwtTestSupport.Issuer, "other-audience", JwtTestSupport.SecretKey)]
        [InlineData(JwtTestSupport.Issuer, JwtTestSupport.Audience, "another-secret-key-with-32-bytes!")]
        public void TryValidateAndCreateUserToken_RejectsTokensFromAnotherIssuerAudienceOrKey(string issuer, string audience, string secretKey)
        {
            var jwt = JwtTestSupport.CreateJwt(new[] { new Claim(ClaimTypes.Name, "jdoe") }, issuer, audience, secretKey);

            var validated = JwtTestSupport.CreateService().TryValidateAndCreateUserToken(jwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void TryValidateAndCreateUserToken_RejectsExpiredTokens()
        {
            var jwt = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "jdoe") }),
                Issuer = JwtTestSupport.Issuer,
                Audience = JwtTestSupport.Audience,
                NotBefore = DateTime.UtcNow.AddHours(-2),
                IssuedAt = DateTime.UtcNow.AddHours(-2),
                Expires = DateTime.UtcNow.AddMinutes(-1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(JwtTestSupport.SecretKey)),
                    SecurityAlgorithms.HmacSha256),
            });

            Assert.False(JwtTestSupport.CreateService().TryValidateAndCreateUserToken(jwt, out _));
        }

        [Fact]
        public void TryValidateAndCreateUserToken_RejectsInvalidApplicationRolesJson()
        {
            var jwt = JwtTestSupport.CreateJwt(new[]
            {
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim("ApplicationRoles", "{not json"),
            });

            var validated = JwtTestSupport.CreateService().TryValidateAndCreateUserToken(jwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void TryValidateAndCreateUserToken_WithInvalidOptions_Throws()
        {
            var jwt = JwtTestSupport.CreateService().CreateJwtFromToken(CreateUserToken());
            var options = JwtTestSupport.CreateOptions();
            options.Issuer = "";

            Assert.Throws<InvalidOperationException>(() => JwtTestSupport.CreateService(options).TryValidateAndCreateUserToken(jwt, out _));
        }

        [Fact]
        public void OnlyIssuer_IssuesWithIssuerAndRejectsAnyOtherIssuer()
        {
            var service = JwtTestSupport.CreateService();

            var jwt = service.CreateJwtFromToken(CreateUserToken());

            Assert.Equal(JwtTestSupport.Issuer, new JsonWebToken(jwt).Issuer);
            Assert.True(service.TryValidateAndCreateUserToken(jwt, out _));
            Assert.False(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer("https://security.test"), out _));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void OnlyValidIssuers_IssuesWithTheFirstEntryAndAcceptsAnyEntry(string issuer)
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(issuer, "", "https://security.test", "https://security2.test"));

            var jwt = service.CreateJwtFromToken(CreateUserToken());

            Assert.Equal("https://security.test", new JsonWebToken(jwt).Issuer);
            Assert.True(service.TryValidateAndCreateUserToken(jwt, out var token));
            Assert.Equal("jdoe", token.Username);
            Assert.True(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer("https://security2.test"), out _));
            Assert.False(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer(JwtTestSupport.Issuer), out _));
        }

        [Fact]
        public void BothProperties_IssuesWithIssuerAndAcceptsEveryConfiguredIssuer()
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(JwtTestSupport.Issuer, "https://security.test", "https://security2.test"));

            Assert.Equal(JwtTestSupport.Issuer, new JsonWebToken(service.CreateJwtFromToken(CreateUserToken())).Issuer);
            Assert.True(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer(JwtTestSupport.Issuer), out _));
            Assert.True(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer("https://security.test"), out _));
            Assert.True(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer("https://security2.test"), out _));
        }

        [Theory]
        [InlineData("other-issuer")]
        [InlineData("https://Security.test")]
        [InlineData("https://security.test/")]
        public void TryValidateAndCreateUserToken_RejectsIssuersNotConfigured(string issuer)
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(JwtTestSupport.Issuer, "https://security.test"));

            var validated = service.TryValidateAndCreateUserToken(CreateJwtWithIssuer(issuer), out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void DuplicatedIssuers_DoNotAffectIssuingOrValidation()
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(JwtTestSupport.Issuer, JwtTestSupport.Issuer, " " + JwtTestSupport.Issuer, "https://security.test", "https://security.test"));

            var jwt = service.CreateJwtFromToken(CreateUserToken());

            Assert.Equal(JwtTestSupport.Issuer, new JsonWebToken(jwt).Issuer);
            Assert.True(service.TryValidateAndCreateUserToken(jwt, out _));
            Assert.True(service.TryValidateAndCreateUserToken(CreateJwtWithIssuer("https://security.test"), out _));
        }

        [Theory]
        [InlineData(JwtTestSupport.Issuer)]
        [InlineData("https://security.test")]
        public void CreateJwtFromToken_WithIssuer_IssuesTheRequestedIssuer(string issuer)
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(JwtTestSupport.Issuer, "https://security.test"));

            var jwt = service.CreateJwtFromToken(CreateUserToken(), issuer);

            Assert.Equal(issuer, new JsonWebToken(jwt).Issuer);
            Assert.True(service.TryValidateAndCreateUserToken(jwt, out var token));
            Assert.Equal("jdoe", token.Username);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("other-issuer")]
        [InlineData("https://Security.test")]
        public void CreateJwtFromToken_WithIssuer_RejectsBlankOrNotAcceptedIssuers(string issuer)
        {
            var service = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(JwtTestSupport.Issuer, "https://security.test"));

            var exception = Assert.Throws<ArgumentException>(() => service.CreateJwtFromToken(CreateUserToken(), issuer));

            Assert.Equal("issuer", exception.ParamName);
        }

        [Fact]
        public void CreateJwtFromToken_WithIssuer_WithInvalidOptions_Throws()
        {
            var options = JwtTestSupport.CreateOptions("");

            Assert.Throws<InvalidOperationException>(() => JwtTestSupport.CreateService(options).CreateJwtFromToken(CreateUserToken(), JwtTestSupport.Issuer));
        }

        [Fact]
        public void CreateJwtFromToken_WritesTheSameClaimsAsBeforeToClaims()
        {
            var token = CreateUserToken();
            token.Roles = new List<string> { "admin", "ventas" };
            token.ApplicationRoles = new List<UserApplicationRole>
            {
                new UserApplicationRole { ApplicationCode = "COM", Roles = new List<string> { "COMPRADOR", "APROBADOR" } },
                new UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "SELLER" } },
            };

            // Claims as built by JsonWebTokenService before 8.4.2, when it did not use UserTokenMapper.ToClaims.
            var legacyClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, token.UserId.ToString()),
                new Claim(ClaimTypes.Name, token.Username),
                new Claim(ClaimTypes.GroupSid, token.TenantCode),
            };
            legacyClaims.AddRange(token.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
            legacyClaims.AddRange(token.ApplicationRoles.Select(applicationRole => new Claim(
                "ApplicationRoles", System.Text.Json.JsonSerializer.Serialize(applicationRole), JsonClaimValueTypes.Json)));

            var current = new JsonWebToken(JwtTestSupport.CreateService().CreateJwtFromToken(token));
            var legacy = new JsonWebToken(JwtTestSupport.CreateJwt(legacyClaims));

            Assert.Equal(UserClaims(legacy), UserClaims(current));
        }

        private static List<(string Type, string Value, string ValueType)> UserClaims(JsonWebToken jwt)
        {
            var registered = new[] { "iss", "aud", "exp", "nbf", "iat" };
            return jwt.Claims
                .Where(claim => !registered.Contains(claim.Type))
                .Select(claim => (claim.Type, claim.Value, claim.ValueType))
                .ToList();
        }

        private static string CreateJwtWithIssuer(string issuer) =>
            JwtTestSupport.CreateJwt(new[] { new Claim(ClaimTypes.Name, "jdoe") }, issuer);

#pragma warning disable CS0618
        [Fact]
        public void CreateTokenFromJwt_ReturnsTheTokenWhenValid()
        {
            var service = JwtTestSupport.CreateService();

            var token = service.CreateTokenFromJwt(service.CreateJwtFromToken(CreateUserToken()));

            Assert.Equal("jdoe", token.Username);
        }

        [Fact]
        public void CreateTokenFromJwt_ThrowsWhenInvalid()
        {
            Assert.Throws<SecurityTokenValidationException>(() => JwtTestSupport.CreateService().CreateTokenFromJwt("not-a-jwt"));
        }
#pragma warning restore CS0618
    }
}
