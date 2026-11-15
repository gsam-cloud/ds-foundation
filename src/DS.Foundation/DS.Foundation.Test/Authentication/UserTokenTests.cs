using DS.Foundation.Authentication;
using System.Text.Json;

namespace DS.Foundation.Test.AuthenticationTests
{
    public class UserTokenTests
    {
        [Fact]
        public void GetRolesAsString_JoinsRolesWithPipe()
        {
            Assert.Equal("a|b", new UserToken { Roles = new List<string> { "a", "b" } }.GetRolesAsString());
            Assert.Equal("", new UserToken { Roles = null }.GetRolesAsString());
        }

        [Fact]
        public void SetRolesAsString_SplitsByPipeAndIgnoresEmptyInput()
        {
            var token = new UserToken();

            token.SetRolesAsString("a|b");
            Assert.Equal(new[] { "a", "b" }, token.Roles);

            token.SetRolesAsString("");
            Assert.Equal(new[] { "a", "b" }, token.Roles);
        }

        [Fact]
        public void Serialization_UsesShortPropertyNames()
        {
            var json = JsonSerializer.Serialize(new UserToken
            {
                UserId = AuthenticationTestGuids.User1,
                UserCode = "1",
                Username = "u",
                TenantCode = "t",
                Roles = new List<string> { "r" },
                ApplicationRoles = new List<UserApplicationRole> { new UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "s" } } },
            });

            Assert.Equal(
                "{\"I\":\"" + AuthenticationTestGuids.User1 + "\",\"C\":\"1\",\"U\":\"u\",\"T\":\"t\",\"R\":[\"r\"],\"AR\":[{\"A\":\"CRM\",\"R\":[\"s\"]}]}",
                json);
        }
    }
}
