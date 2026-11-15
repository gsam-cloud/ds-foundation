using DS.Foundation.Authentication;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using System.Text.Json;

namespace DS.Foundation.Test.AuthenticationTests
{
    public class UserHelperTests
    {
        private static UserHelper CreateHelper(params Claim[] claims) =>
            new UserHelper(new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")));

        private static Claim ApplicationRoles(string json) =>
            new Claim("ApplicationRoles", json, JsonClaimValueTypes.Json);

        [Fact]
        public void ReadsUserClaims()
        {
            var helper = CreateHelper(
                new Claim(ClaimTypes.NameIdentifier, AuthenticationTestGuids.User7.ToString("D")),
                new Claim(ClaimTypes.Name, "jdoe"),
                new Claim("Nickname", "John"));

            Assert.Equal(AuthenticationTestGuids.User7, helper.UserId);
            Assert.Equal("jdoe", helper.Username);
            Assert.Equal("John", helper.Nickname);
        }

        [Fact]
        public void UsesDefaultsForMissingClaims()
        {
            var helper = CreateHelper();

            Assert.Equal(Guid.Empty, helper.UserId);
            Assert.Equal("", helper.Username);
            Assert.Equal("", helper.Nickname);
            Assert.Empty(helper.Roles);
            Assert.Empty(helper.ApplicationRoles);
            Assert.Empty(helper.GetApplicationRoles("CRM"));
        }

        [Fact]
        public void Roles_AcceptsOneClaimPerRoleAndLegacyPipeFormat()
        {
            var helper = CreateHelper(
                new Claim(ClaimTypes.Role, "admin"),
                new Claim(ClaimTypes.Role, " sales | ADMIN ||"));

            Assert.Equal(new[] { "admin", "sales" }, helper.Roles);
        }

        [Fact]
        public void IsInRoles_ReturnsTrueWhenTheUserHasAnyRole()
        {
            var helper = CreateHelper(new Claim(ClaimTypes.Role, "sales"));

            Assert.True(helper.IsInRole("sales"));
            Assert.False(helper.IsInRole("admin"));
            Assert.True(helper.IsInRoles("admin", "sales"));
            Assert.False(helper.IsInRoles("admin", "audit"));
        }

        [Fact]
        public void ApplicationRoles_ReadsObjectsAndArraysAndMergesByApplication()
        {
            var helper = CreateHelper(
                ApplicationRoles("{\"A\":\"CRM\",\"R\":[\"SELLER\"]}"),
                ApplicationRoles("[{\"A\":\"crm\",\"R\":[\"seller\",\"ADMIN\"]},{\"A\":\"ERP\",\"R\":null},null]"),
                ApplicationRoles("  "));

            Assert.Equal(2, helper.ApplicationRoles.Count);
            Assert.Equal(new[] { "SELLER", "ADMIN" }, helper.GetApplicationRoles("Crm"));
            Assert.Empty(helper.GetApplicationRoles("ERP"));
            Assert.Empty(helper.GetApplicationRoles("HR"));
        }

        [Fact]
        public void ApplicationRoles_ThrowsForInvalidJson()
        {
            var helper = CreateHelper(new Claim("ApplicationRoles", "{not json"));

            Assert.ThrowsAny<JsonException>(() => helper.ApplicationRoles);
        }
    }
}
