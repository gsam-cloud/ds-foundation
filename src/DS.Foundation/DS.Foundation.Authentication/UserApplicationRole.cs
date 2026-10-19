using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DS.Foundation.Authentication
{
    /// <summary>
    /// Represents the roles assigned to a user in one application.
    /// </summary>
    public class UserApplicationRole
    {
        /// <summary>
        /// Gets or sets the application code.
        /// </summary>
        [JsonPropertyName("A")]
        public string ApplicationCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the role codes assigned in the application.
        /// </summary>
        [JsonPropertyName("R")]
        public List<string> Roles { get; set; } = new List<string>();
    }
}