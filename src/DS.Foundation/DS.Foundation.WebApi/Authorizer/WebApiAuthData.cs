using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Auth
{
    public class WebApiAuthData
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";

        /// <summary>
        /// UTC instant when <see cref="AccessToken"/> expires, or <c>null</c> when it does not expire or the server does not say.
        /// Consumers request a new token before this instant.
        /// </summary>
        public DateTimeOffset? ExpiresAt { get; set; }
    }
}
