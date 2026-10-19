using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Security
{

    /// <summary>
    /// Esto representa el acceso a un microservicio mediante ApiKey
    /// </summary>
    public class WebApiAuthorization
    {
        /// <summary>
        /// key used in http header entry
        /// </summary>
        public string Key { get; set; } = "";

        /// <summary>
        /// type for authentication mode, ex: ApiKey, Bearer, etc
        /// </summary>
        public string Type { get; set; } = "";

        /// <summary>
        /// value used in http header entry
        /// </summary>
        public string AccessToken { get; set; } = "";

        /// <summary>
        /// used for refreshing expired access token
        /// </summary>
        public string RefreshToken { get; set; } = "";

        /// <summary>
        /// UTC instant when <see cref="AccessToken"/> expires, or <c>null</c> when it does not expire.
        /// When the context also has <see cref="WebApiAuthentication"/> credentials, an expired authorization is replaced
        /// by a new one before sending the request.
        /// </summary>
        public DateTimeOffset? ExpiresAt { get; set; }
    }
}
