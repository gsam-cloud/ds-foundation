using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using DS.Foundation.Authentication;
using DS.Foundation.Authentication.JwtBearerAuthentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace DS.Foundation.Test.AuthenticationTests
{
    /// <summary>
    /// Runs <c>AddJwtBearerAuthentication</c> inside a real ASP.NET Core pipeline, so a mismatch between
    /// the IdentityModel versions brought by JwtBearer and by DS.Foundation.Authentication shows up here.
    /// </summary>
    public class JwtBearerIntegrationTests
    {
        private static Task<IHost> StartHostAsync() =>
            StartHostAsync(new Dictionary<string, string> { ["System:Authentication:Jwt:Issuer"] = JwtTestSupport.Issuer });

        private static async Task<IHost> StartHostAsync(Dictionary<string, string> issuerSettings)
        {
            var settings = new Dictionary<string, string>(issuerSettings)
            {
                ["System:Authentication:Jwt:Audience"] = JwtTestSupport.Audience,
                ["System:Authentication:Jwt:SecretKey"] = JwtTestSupport.SecretKey,
                ["System:Authentication:Jwt:ClockSkewSeconds"] = "0",
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

            return await new HostBuilder()
                .ConfigureWebHost(webHost => webHost
                    .UseTestServer()
                    .ConfigureServices(services =>
                    {
                        services.AddRouting();
                        services.AddAuthorization();
                        services.AddJwtBearerAuthentication(configuration);
                    })
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(endpoints => endpoints
                            .MapGet("/me", (HttpContext context) =>
                            {
                                var token = context.RequestServices.GetRequiredService<UserToken>();
                                return $"{token.UserId}|{token.Username}|{token.TenantCode}|{string.Join(",", token.Roles)}";
                            })
                            .RequireAuthorization());
                    }))
                .StartAsync();
        }

        private static async Task<HttpResponseMessage> GetMeAsync(IHost host, string jwt)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/me");
            if (jwt != null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
            }
            return await host.GetTestClient().SendAsync(request);
        }

        private static UserToken CreateUserToken() => new UserToken
        {
            UserId = AuthenticationTestGuids.User42,
            Username = "jdoe",
            TenantCode = "T1",
            Roles = new List<string> { "admin", "ventas" },
        };

        [Fact]
        public async Task ValidJwt_IsAcceptedAndMappedToUserToken()
        {
            using var host = await StartHostAsync();
            var jwt = JwtTestSupport.CreateService().CreateJwtFromToken(CreateUserToken());

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(AuthenticationTestGuids.User42 + "|jdoe|T1|admin,ventas", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task MissingJwt_IsRejected()
        {
            using var host = await StartHostAsync();

            var response = await GetMeAsync(host, null);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData(JwtTestSupport.Issuer, JwtTestSupport.Audience, "another-secret-key-0123456789abcdef")]
        [InlineData("other-issuer", JwtTestSupport.Audience, JwtTestSupport.SecretKey)]
        [InlineData(JwtTestSupport.Issuer, "other-audience", JwtTestSupport.SecretKey)]
        public async Task JwtWithWrongKeyIssuerOrAudience_IsRejected(string issuer, string audience, string secretKey)
        {
            using var host = await StartHostAsync();
            var jwt = JwtTestSupport.CreateJwt(new[] { new Claim(ClaimTypes.Name, "jdoe") }, issuer, audience, secretKey);

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData("https://security.test")]
        [InlineData("https://security2.test")]
        public async Task OnlyValidIssuers_AcceptsAnyConfiguredIssuer(string issuer)
        {
            using var host = await StartHostAsync(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:ValidIssuers:0"] = "https://security.test",
                ["System:Authentication:Jwt:ValidIssuers:1"] = "https://security2.test",
            });
            var jwt = JwtTestSupport.CreateService(JwtTestSupport.CreateOptions(null, "https://security.test", "https://security2.test"))
                .CreateJwtFromToken(CreateUserToken(), issuer);

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(AuthenticationTestGuids.User42 + "|jdoe|T1|admin,ventas", await response.Content.ReadAsStringAsync());
        }

        [Theory]
        [InlineData(JwtTestSupport.Issuer)]
        [InlineData("https://security.test")]
        [InlineData("https://security2.test")]
        public async Task BothProperties_AcceptIssuerAndEveryValidIssuer(string issuer)
        {
            using var host = await StartHostAsync(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:Issuer"] = JwtTestSupport.Issuer,
                ["System:Authentication:Jwt:ValidIssuers:0"] = "https://security.test",
                ["System:Authentication:Jwt:ValidIssuers:1"] = "https://security2.test",
                ["System:Authentication:Jwt:ValidIssuers:2"] = JwtTestSupport.Issuer,
            });
            var jwt = JwtTestSupport.CreateJwt(new[] { new Claim(ClaimTypes.Name, "jdoe") }, issuer);

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Theory]
        [InlineData("other-issuer")]
        [InlineData("https://Security.test")]
        public async Task IssuerNotConfigured_IsRejected(string issuer)
        {
            using var host = await StartHostAsync(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:Issuer"] = JwtTestSupport.Issuer,
                ["System:Authentication:Jwt:ValidIssuers:0"] = "https://security.test",
            });
            var jwt = JwtTestSupport.CreateJwt(new[] { new Claim(ClaimTypes.Name, "jdoe") }, issuer);

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task NoIssuerConfigured_FailsAtStartup()
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => StartHostAsync(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:Issuer"] = "",
                ["System:Authentication:Jwt:ValidIssuers:0"] = " ",
            }));

            Assert.Equal("System:Authentication:Jwt:Issuer or System:Authentication:Jwt:ValidIssuers is required.", exception.Message);
        }

        [Fact]
        public async Task ExpiredJwt_IsRejected()
        {
            using var host = await StartHostAsync();
            var jwt = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "jdoe") }),
                Issuer = JwtTestSupport.Issuer,
                Audience = JwtTestSupport.Audience,
                NotBefore = DateTime.UtcNow.AddHours(-2),
                IssuedAt = DateTime.UtcNow.AddHours(-2),
                Expires = DateTime.UtcNow.AddHours(-1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTestSupport.SecretKey)),
                    SecurityAlgorithms.HmacSha256),
            });

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task UnsignedJwt_IsRejected()
        {
            using var host = await StartHostAsync();
            var jwt = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "jdoe") }),
                Issuer = JwtTestSupport.Issuer,
                Audience = JwtTestSupport.Audience,
                Expires = DateTime.UtcNow.AddMinutes(5),
            });

            var response = await GetMeAsync(host, jwt);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public void IdentityModelAssemblies_ShareOneVersion()
        {
            var versions = new[]
            {
                typeof(TokenValidationParameters),
                typeof(JsonWebTokenHandler),
                typeof(JwtSecurityTokenHandler),
                typeof(OpenIdConnectConfiguration),
            }.ToDictionary(type => type.Assembly.GetName().Name, type => type.Assembly.GetName().Version);

            Assert.True(versions.Values.Distinct().Count() == 1,
                "IdentityModel versions differ: " + string.Join(", ", versions.Select(kv => $"{kv.Key} {kv.Value}")));
        }
    }
}
