using DS.Foundation.Authentication.ApiKeyAuthentication;
using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Authentication.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DS.Foundation.Test.AuthenticationTests
{
    public class AuthenticationConfigurationTests
    {
        private const string IssuerRequiredMessage =
            "System:Authentication:Jwt:Issuer or System:Authentication:Jwt:ValidIssuers is required.";

        private static IConfiguration CreateConfiguration(Dictionary<string, string> values) =>
            new ConfigurationBuilder().AddInMemoryCollection(values).Build();

        private static JwtAuthenticationOptions BindOptions(IConfiguration configuration) =>
            new ServiceCollection()
                .AddJwtAuthentication(configuration)
                .BuildServiceProvider()
                .GetRequiredService<IOptions<JwtAuthenticationOptions>>()
                .Value;

        [Fact]
        public void JwtAuthenticationOptions_HasSafeDefaults()
        {
            var options = new JwtAuthenticationOptions();

            Assert.Equal("System:Authentication:Jwt", JwtAuthenticationOptions.SectionName);
            Assert.Equal(60, options.TokenLifetimeMinutes);
            Assert.Equal(30, options.ClockSkewSeconds);
            Assert.True(options.RequireHttpsMetadata);
            Assert.NotNull(options.ValidIssuers);
            Assert.Empty(options.ValidIssuers);
        }

        [Fact]
        public void JwtAuthenticationOptions_OnlyIssuer_IsAcceptedAndUsedAsDefault()
        {
            var options = JwtTestSupport.CreateOptions("iss");

            options.Validate();

            Assert.Equal(new[] { "iss" }, options.GetAcceptedIssuers());
            Assert.Equal("iss", options.GetDefaultIssuer());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void JwtAuthenticationOptions_OnlyValidIssuers_IsValidAndDefaultsToTheFirstEntry(string issuer)
        {
            var options = JwtTestSupport.CreateOptions(issuer, " ", "https://security.test", null, "legacy");

            options.Validate();

            Assert.Equal(new[] { "https://security.test", "legacy" }, options.GetAcceptedIssuers());
            Assert.Equal("https://security.test", options.GetDefaultIssuer());
        }

        [Fact]
        public void JwtAuthenticationOptions_BothProperties_AcceptsAllAndDefaultsToIssuer()
        {
            var options = JwtTestSupport.CreateOptions("DS.Security", "https://security.test", "https://security2.test");

            Assert.Equal(new[] { "DS.Security", "https://security.test", "https://security2.test" }, options.GetAcceptedIssuers());
            Assert.Equal("DS.Security", options.GetDefaultIssuer());
        }

        [Fact]
        public void JwtAuthenticationOptions_GetAcceptedIssuers_TrimsAndRemovesDuplicates()
        {
            var options = JwtTestSupport.CreateOptions(" DS.Security ", "DS.Security", "https://security.test ", "https://security.test");

            Assert.Equal(new[] { "DS.Security", "https://security.test" }, options.GetAcceptedIssuers());
            Assert.Equal("DS.Security", options.GetDefaultIssuer());
        }

        [Fact]
        public void JwtAuthenticationOptions_GetAcceptedIssuers_IsCaseSensitive()
        {
            var options = JwtTestSupport.CreateOptions("https://security.test", "https://Security.test");

            Assert.Equal(new[] { "https://security.test", "https://Security.test" }, options.GetAcceptedIssuers());
        }

        [Fact]
        public void JwtAuthenticationOptions_NullValidIssuers_FallsBackToIssuer()
        {
            var options = JwtTestSupport.CreateOptions("iss");
            options.ValidIssuers = null;

            options.Validate();

            Assert.Equal(new[] { "iss" }, options.GetAcceptedIssuers());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void JwtAuthenticationOptions_Validate_FailsWhenNoIssuerIsConfigured(string issuer)
        {
            var withEmptyList = JwtTestSupport.CreateOptions(issuer);
            var withBlankEntries = JwtTestSupport.CreateOptions(issuer, "", " ", null);

            Assert.Equal(IssuerRequiredMessage, Assert.Throws<InvalidOperationException>(withEmptyList.Validate).Message);
            Assert.Equal(IssuerRequiredMessage, Assert.Throws<InvalidOperationException>(withBlankEntries.Validate).Message);
            Assert.Null(withBlankEntries.GetDefaultIssuer());
        }

        [Theory]
        [InlineData("", "aud", JwtTestSupport.SecretKey, IssuerRequiredMessage)]
        [InlineData(null, "aud", JwtTestSupport.SecretKey, IssuerRequiredMessage)]
        [InlineData("iss", " ", JwtTestSupport.SecretKey, "Audience")]
        [InlineData("iss", "aud", "", "SecretKey is required")]
        [InlineData("iss", "aud", "0123456789abcdef0123456789abcde", "at least 32 bytes")]
        public void JwtAuthenticationOptions_Validate_RejectsMissingOrWeakValues(string issuer, string audience, string secretKey, string expectedMessage)
        {
            var options = new JwtAuthenticationOptions { Issuer = issuer, Audience = audience, SecretKey = secretKey };

            var exception = Assert.Throws<InvalidOperationException>(options.Validate);

            Assert.Contains(expectedMessage, exception.Message);
        }

        [Fact]
        public void JwtAuthenticationOptions_Validate_AcceptsCompleteOptions()
        {
            JwtTestSupport.CreateOptions().Validate();
        }

        [Fact]
        public void JwtTokenValidation_CreatesStrictParameters()
        {
            var options = JwtTestSupport.CreateOptions();
            options.ClockSkewSeconds = 15;

            var parameters = JwtTokenValidation.CreateValidationParameters(options);

            Assert.True(parameters.ValidateIssuerSigningKey);
            Assert.True(parameters.ValidateIssuer);
            Assert.True(parameters.ValidateAudience);
            Assert.True(parameters.ValidateLifetime);
            Assert.Equal(new[] { JwtTestSupport.Issuer }, parameters.ValidIssuers);
            Assert.Null(parameters.IssuerValidator);
            Assert.Equal(JwtTestSupport.Audience, parameters.ValidAudience);
            Assert.Equal(TimeSpan.FromSeconds(15), parameters.ClockSkew);
            Assert.Equal(new[] { SecurityAlgorithms.HmacSha256 }, parameters.ValidAlgorithms);
            Assert.IsType<SymmetricSecurityKey>(parameters.IssuerSigningKey);
        }

        [Fact]
        public void JwtTokenValidation_AcceptsTheIssuersOfBothProperties()
        {
            var parameters = JwtTokenValidation.CreateValidationParameters(JwtTestSupport.CreateOptions("DS.Security", "https://security.test", "DS.Security"));

            Assert.True(parameters.ValidateIssuer);
            Assert.Null(parameters.IssuerValidator);
            Assert.Equal(new[] { "DS.Security", "https://security.test" }, parameters.ValidIssuers);
        }

        [Fact]
        public void JwtTokenValidation_AcceptsOnlyValidIssuers()
        {
            var parameters = JwtTokenValidation.CreateValidationParameters(JwtTestSupport.CreateOptions("", "https://security.test"));

            Assert.True(parameters.ValidateIssuer);
            Assert.Equal(new[] { "https://security.test" }, parameters.ValidIssuers);
        }

        [Fact]
        public void JwtTokenValidation_RejectsInvalidOptions()
        {
            Assert.Throws<InvalidOperationException>(() => JwtTokenValidation.CreateValidationParameters(new JwtAuthenticationOptions()));
        }

        [Fact]
        public void AddJwtAuthentication_BindsTheJwtSection()
        {
            var configuration = CreateConfiguration(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:Issuer"] = "iss",
                ["System:Authentication:Jwt:Audience"] = "aud",
                ["System:Authentication:Jwt:SecretKey"] = JwtTestSupport.SecretKey,
                ["System:Authentication:Jwt:TokenLifetimeMinutes"] = "5",
            });

            var options = new ServiceCollection()
                .AddJwtAuthentication(configuration)
                .BuildServiceProvider()
                .GetRequiredService<IOptions<JwtAuthenticationOptions>>()
                .Value;

            Assert.Equal("iss", options.Issuer);
            Assert.Equal("aud", options.Audience);
            Assert.Equal(JwtTestSupport.SecretKey, options.SecretKey);
            Assert.Equal(5, options.TokenLifetimeMinutes);
            Assert.Empty(options.ValidIssuers);
        }

        [Fact]
        public void AddJwtAuthentication_BindsValidIssuers()
        {
            var configuration = CreateConfiguration(new Dictionary<string, string>
            {
                ["System:Authentication:Jwt:ValidIssuers:0"] = "https://security.test",
                ["System:Authentication:Jwt:ValidIssuers:1"] = "DS.Security",
                ["System:Authentication:Jwt:Audience"] = "aud",
                ["System:Authentication:Jwt:SecretKey"] = JwtTestSupport.SecretKey,
            });

            var options = BindOptions(configuration);

            Assert.Equal("", options.Issuer);
            Assert.Equal(new[] { "https://security.test", "DS.Security" }, options.ValidIssuers);
            Assert.Equal("https://security.test", options.GetDefaultIssuer());
            options.Validate();
        }

        [Fact]
        public void AddJwtAuthentication_BindsIssuerAndValidIssuersFromEnvironmentVariables()
        {
            var prefix = $"DSFT_{Guid.NewGuid():N}_";
            var variables = new Dictionary<string, string>
            {
                [prefix + "System__Authentication__Jwt__Issuer"] = "DS.Security",
                [prefix + "System__Authentication__Jwt__ValidIssuers__0"] = "https://security.test",
                [prefix + "System__Authentication__Jwt__ValidIssuers__1"] = "https://security2.test",
            };

            try
            {
                foreach (var variable in variables)
                {
                    Environment.SetEnvironmentVariable(variable.Key, variable.Value);
                }

                var options = BindOptions(new ConfigurationBuilder().AddEnvironmentVariables(prefix).Build());

                Assert.Equal("DS.Security", options.Issuer);
                Assert.Equal(new[] { "https://security.test", "https://security2.test" }, options.ValidIssuers);
                Assert.Equal(new[] { "DS.Security", "https://security.test", "https://security2.test" }, options.GetAcceptedIssuers());
            }
            finally
            {
                foreach (var variable in variables)
                {
                    Environment.SetEnvironmentVariable(variable.Key, null);
                }
            }
        }

        [Fact]
        public void ApiKeyValidator_AcceptsOnlyTheConfiguredKey()
        {
            var validator = new ApiKeyValidator(CreateConfiguration(new Dictionary<string, string> { ["System:ApiKey"] = "key-1" }));

            Assert.True(validator.IsValid("key-1"));
            Assert.False(validator.IsValid("key-2"));
            Assert.False(validator.IsValid(null));
        }

        [Fact]
        public void ApiKeyValidator_RejectsEverythingWhenNoKeyIsConfigured()
        {
            var validator = new ApiKeyValidator(CreateConfiguration(new Dictionary<string, string>()));

            Assert.False(validator.IsValid(""));
            Assert.False(validator.IsValid(null));
        }

        [Fact]
        public void OmniLayerCookieService_ReturnsEmptyJwt()
        {
            Assert.Equal("", new OmniLayerCookieService().GetCurrentJwt());
        }
    }
}
