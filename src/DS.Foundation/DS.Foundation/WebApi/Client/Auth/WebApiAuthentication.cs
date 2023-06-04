using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Auth
{

    /// <summary>
    /// user for request access token
    /// </summary>
    public class WebApiAuthentication
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }
}
