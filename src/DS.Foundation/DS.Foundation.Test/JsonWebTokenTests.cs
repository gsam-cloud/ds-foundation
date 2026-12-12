using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Authentication.Services;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace DS.Foundation.Test
{
    public class JsonWebTokenTests
        (ServiceContainerFixture _serviceContainer)
        : IClassFixture<ServiceContainerFixture>
    {
        [Fact]
        public void JsonWebTokenTest_Encode_Decode()
        {
            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var jwt = service.CreateJwtFromToken(new Authentication.UserToken()
            {
                Username = "UserCode",
                TenantCode = "TenantCode",
                Roles = new List<string>() { "A", "B", "C" },
                ApplicationRoles = new List<Authentication.UserApplicationRole>
                {
                    new Authentication.UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "SELLER" } },
                    new Authentication.UserApplicationRole { ApplicationCode = "ERP", Roles = new List<string> { "ADMIN" } }
                }
            });

            var validated = service.TryValidateAndCreateUserToken(jwt, out var token);
            Assert.True(validated);
            Assert.NotNull(token);
            Assert.Equal("UserCode", token.Username);
            Assert.Equal("TenantCode", token.TenantCode);
            Assert.Equal("A", token.Roles[0]);
            Assert.Equal("B", token.Roles[1]);
            Assert.Equal("C", token.Roles[2]);
            Assert.Equal(2, token.ApplicationRoles.Count);
            Assert.Equal("CRM", token.ApplicationRoles[0].ApplicationCode);
            Assert.Equal("SELLER", token.ApplicationRoles[0].Roles[0]);
            Assert.Equal("ERP", token.ApplicationRoles[1].ApplicationCode);
            Assert.Equal("ADMIN", token.ApplicationRoles[1].Roles[0]);

            var mapped = Authentication.UserTokenMapper.FromJsonWebToken(new JsonWebToken(jwt));
            Assert.Equal(new[] { "A", "B", "C" }, mapped.Roles);
            Assert.Equal(2, mapped.ApplicationRoles.Count);
            Assert.Equal("ERP", mapped.ApplicationRoles[1].ApplicationCode);
        }

        [Fact]
        public void JsonWebTokenTest_EmitsOneRoleClaimPerRole()
        {
            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var jwt = service.CreateJwtFromToken(new Authentication.UserToken()
            {
                Username = "UserCode",
                Roles = new List<string>() { "A", "B" }
            });

            var roleClaims = new JsonWebToken(jwt).Claims.Where(claim => claim.Type == ClaimTypes.Role).Select(claim => claim.Value);
            Assert.Equal(new[] { "A", "B" }, roleClaims);

            var principal = new ClaimsPrincipal(new ClaimsIdentity(new JsonWebToken(jwt).Claims, "Test"));
            Assert.True(principal.IsInRole("B"));
        }

        [Fact]
        public void JsonWebTokenTest_ReadsRolesSeparatedByPipe()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false)
                .Build();
            var jwtOptions = configuration.GetSection(JwtAuthenticationOptions.SectionName).Get<JwtAuthenticationOptions>();

            var legacyJwt = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "1"),
                    new Claim(ClaimTypes.Name, "UserCode"),
                    new Claim(ClaimTypes.Role, "A|B"),
                    new Claim(ClaimTypes.GroupSid, "TenantCode"),
                }),
                Issuer = jwtOptions.Issuer,
                Audience = jwtOptions.Audience,
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    SecurityAlgorithms.HmacSha256),
            });

            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var validated = service.TryValidateAndCreateUserToken(legacyJwt, out var token);

            Assert.True(validated);
            Assert.Equal(new[] { "A", "B" }, token.Roles);
            Assert.Equal(new[] { "A", "B" }, Authentication.UserTokenMapper.FromJsonWebToken(new JsonWebToken(legacyJwt)).Roles);
        }

        [Fact]
        public void JsonWebTokenTest_MergesDuplicatedApplicationRoles()
        {
            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var jwt = service.CreateJwtFromToken(new Authentication.UserToken()
            {
                Username = "UserCode",
                ApplicationRoles = new List<Authentication.UserApplicationRole>
                {
                    new Authentication.UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "SELLER" } },
                    new Authentication.UserApplicationRole { ApplicationCode = "crm", Roles = new List<string> { "seller", "ADMIN" } }
                }
            });

            var validated = service.TryValidateAndCreateUserToken(jwt, out var token);

            Assert.True(validated);
            var applicationRole = Assert.Single(token.ApplicationRoles);
            Assert.Equal("CRM", applicationRole.ApplicationCode);
            Assert.Equal(new[] { "SELLER", "ADMIN" }, applicationRole.Roles);
        }

        [Fact]
        public void JsonWebTokenTest_RejectsTamperedToken()
        {
            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var jwt = service.CreateJwtFromToken(new Authentication.UserToken()
            {
                Username = "UserCode",
                TenantCode = "TenantCode",
                Roles = new List<string>() { "Admin" }
            });

            // Cambiar el último carácter de la firma no es un adulterio fiable:
            // en base64url los bits de padding se ignoran y Microsoft.IdentityModel
            // en Linux puede seguir validando el HMAC. Hay que alterar el payload.
            var parts = jwt.Split('.');
            Assert.Equal(3, parts.Length);
            var payload = parts[1].ToCharArray();
            var index = payload.Length / 2;
            payload[index] = payload[index] == 'A' ? 'B' : 'A';
            parts[1] = new string(payload);
            var tamperedJwt = string.Join(".", parts);
            var validated = service.TryValidateAndCreateUserToken(tamperedJwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void JsonWebTokenTest_RejectsExpiredToken()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false)
                .Build();
            var jwtOptions = configuration.GetSection(JwtAuthenticationOptions.SectionName).Get<JwtAuthenticationOptions>();

            var handler = new JsonWebTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "1"),
                    new Claim(ClaimTypes.Name, "UserCode"),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim(ClaimTypes.GroupSid, "TenantCode"),
                }),
                Issuer = jwtOptions.Issuer,
                Audience = jwtOptions.Audience,
                IssuedAt = DateTime.UtcNow.AddHours(-2),
                Expires = DateTime.UtcNow.AddHours(-1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    SecurityAlgorithms.HmacSha256),
            };

            var expiredJwt = handler.CreateToken(descriptor);
            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var validated = service.TryValidateAndCreateUserToken(expiredJwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void JsonWebTokenTest_RejectsUnsignedToken()
        {
            var handler = new JsonWebTokenHandler();
            var unsignedJwt = handler.CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "1"),
                    new Claim(ClaimTypes.Name, "Attacker"),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim(ClaimTypes.GroupSid, "TenantCode"),
                }),
            });

            var service = _serviceContainer.GetService<JsonWebTokenService>();
            var validated = service.TryValidateAndCreateUserToken(unsignedJwt, out var token);

            Assert.False(validated);
            Assert.Null(token);
        }

        [Fact]
        public void GetFoundationServices()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddFoundationServices(new IServiceRepository[]
            {
                new DS.Foundation.Services.ServiceRepository(),
                new DS.Foundation.Authentication.Services.ServiceRepository()
            });
        }
    }
}
