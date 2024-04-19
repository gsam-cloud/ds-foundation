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

        [JsonPropertyName("U")]
        public string User { get; set; } = string.Empty;

        [JsonPropertyName("T")]
        public string Tenant { get; set; } = string.Empty;

        [JsonPropertyName("R")]
        public List<string> Roles { get; set; } = new List<string>(0);

    }

    [JsonSerializable(typeof(DsToken[]))]
    internal partial class DsTokenJsonSerializerContext : JsonSerializerContext
    {

    }
}
