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
    }
}
