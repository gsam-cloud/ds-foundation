using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DS.Foundation.Authentication
{
    public class UserToken
    {
        public static readonly object AuthenticationObjectKey = new object();

        [JsonPropertyName("I")]
        public Guid UserId { get; set; } = default;

        [JsonPropertyName("C")]
        public string UserCode { get; set; } = "";

        [JsonPropertyName("U")]
        public string Username { get; set; } = "";

        [JsonPropertyName("T")]
        public string TenantCode { get; set; } = "";

        [JsonPropertyName("R")]
        public List<string> Roles { get; set; } = new List<string>();

        [JsonPropertyName("AR")]
        public List<UserApplicationRole> ApplicationRoles { get; set; } = new List<UserApplicationRole>();

        public string GetRolesAsString()
        {
            if (Roles == null) return "";
            return string.Join("|", Roles);
        }

        public void SetRolesAsString(string roles)
        {
            if (string.IsNullOrEmpty(roles)) return;
            var array = roles.Split('|');
            Roles = new List<string>(array);
        }

        /// <summary>
        /// Replaces <see cref="ApplicationRoles"/> with the roles read from the JSON values of the ApplicationRoles claims.
        /// Entries with the same application code (case-insensitive) are merged and their roles deduplicated.
        /// </summary>
        /// <exception cref="JsonException">A value is not valid JSON for <see cref="UserApplicationRole"/>.</exception>
        internal void SetApplicationRoles(IEnumerable<string> applicationRolesJsonValues)
        {
            var parsed = new List<UserApplicationRole>();
            foreach (var applicationRolesJson in applicationRolesJsonValues)
            {
                if (string.IsNullOrWhiteSpace(applicationRolesJson))
                {
                    continue;
                }

                if (applicationRolesJson.TrimStart().StartsWith("["))
                {
                    var applicationRoles = JsonSerializer.Deserialize<List<UserApplicationRole>>(applicationRolesJson);
                    if (applicationRoles != null)
                    {
                        parsed.AddRange(applicationRoles.Where(x => x != null));
                    }
                }
                else
                {
                    var applicationRole = JsonSerializer.Deserialize<UserApplicationRole>(applicationRolesJson);
                    if (applicationRole != null)
                    {
                        parsed.Add(applicationRole);
                    }
                }
            }

            this.ApplicationRoles = parsed
                .GroupBy(x => x.ApplicationCode ?? "", StringComparer.OrdinalIgnoreCase)
                .Select(group => new UserApplicationRole
                {
                    ApplicationCode = group.First().ApplicationCode ?? "",
                    Roles = group
                        .SelectMany(x => x.Roles ?? new List<string>())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList(),
                })
                .ToList();
        }

        /// <summary>
        /// Replaces <see cref="Roles"/> with the values of the <see cref="ClaimTypes.Role"/> claims, one role per claim.
        /// Values containing '|' (format used before 8.4.0) are split. Roles are trimmed and deduplicated (case-insensitive).
        /// </summary>
        internal void SetRoles(IEnumerable<string> roleClaimValues)
        {
            this.Roles = ParseRoleClaimValues(roleClaimValues);
        }

        internal static List<string> ParseRoleClaimValues(IEnumerable<string> roleClaimValues)
        {
            return roleClaimValues
                .Where(value => value != null)
                .SelectMany(value => value.Split('|'))
                .Select(role => role.Trim())
                .Where(role => role.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

    }
}
