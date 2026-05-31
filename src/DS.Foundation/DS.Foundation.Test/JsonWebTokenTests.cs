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
                Roles = new List<string>() { "A", "B", "C" }
            });

            var validated = service.TryValidateAndCreateUserToken(jwt, out var token);
            Assert.True(validated);
            Assert.NotNull(token);
            Assert.Equal("UserCode", token.Username);
            Assert.Equal("TenantCode", token.TenantCode);
            Assert.Equal("A", token.Roles[0]);
            Assert.Equal("B", token.Roles[1]);
            Assert.Equal("C", token.Roles[2]);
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

            var tamperedJwt = jwt.Substring(0, jwt.Length - 1) + (jwt[^1] == 'a' ? 'b' : 'a');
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
