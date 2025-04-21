using Microsoft.Extensions.ObjectPool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication
{
    public class UserToken
    {
        public static readonly object AuthenticationObjectKey = new();

        [JsonPropertyName("I")]
        public long UserId { get; set; } = 0;

        [JsonPropertyName("C")]
        public string UserCode { get; set; } = "";
        
        [JsonPropertyName("U")]
        public string Username { get; set; } = "";

        [JsonPropertyName("T")]
        public string TenantCode { get; set; } = "";

        [JsonPropertyName("R")]
        public List<string> Roles { get; set; } = new List<string>(0);

        public string GetRolesAsString()
        {
            if (Roles == null) return "";
            return string.Join("|", Roles);
        }

        public void SetRolesAsString(string roles)
        {
            if (string.IsNullOrEmpty(roles)) return;
            var array = roles.Split("|");
            Roles = new List<string>(array);
        }
    }
}
