using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security
{
    public class DsToken
    {
        public static readonly object JwtAuthenticationMiddlewareObjectKey = new();

        [JsonPropertyName("T")]
        public string TenantCode { get; set; } = string.Empty;

        [JsonPropertyName("U")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("R")]
        public List<string> Roles { get; set; } = new List<string>(0);

        public string GetRolesAsString()
        {
            if (this.Roles == null) return "";

            return string.Join("|", this.Roles);
        }

        public void SetRolesAsString(string roles)
        {
            if (string.IsNullOrEmpty(roles)) return;
            var array = roles.Split("|");
            this.Roles = new List<string>(array);
        }

    }

    [JsonSerializable(typeof(DsToken[]))]
    internal partial class DsTokenJsonSerializerContext : JsonSerializerContext
    {

    }
}
