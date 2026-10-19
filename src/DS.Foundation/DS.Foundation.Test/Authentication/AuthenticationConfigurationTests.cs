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
        private static IConfiguration CreateConfiguration(Dictionary<string, string> values) =>
            new ConfigurationBuilder().AddInMemoryCollection(values).Build();

        [Fact]
        public void JwtAuthenticationOptions_HasSafeDefaults()
        {
            var options = new JwtAuthenticationOptions();

            Assert.Equal("System:Authentication:Jwt", JwtAuthenticationOptions.SectionName);
            Assert.Equal(60, options.TokenLifetimeMinutes);
            Assert.Equal(30, options.ClockSkewSeconds);
            Assert.True(options.RequireHttpsMetadata);
        }

        [Theory]
        [InlineData("", "aud", JwtTestSupport.SecretKey, "Issuer")]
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
            Assert.Equal(JwtTestSupport.Issuer, parameters.ValidIssuer);
            Assert.Equal(JwtTestSupport.Audience, parameters.ValidAudience);
            Assert.Equal(TimeSpan.FromSeconds(15), parameters.ClockSkew);
            Assert.Equal(new[] { SecurityAlgorithms.HmacSha256 }, parameters.ValidAlgorithms);
            Assert.IsType<SymmetricSecurityKey>(parameters.IssuerSigningKey);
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
