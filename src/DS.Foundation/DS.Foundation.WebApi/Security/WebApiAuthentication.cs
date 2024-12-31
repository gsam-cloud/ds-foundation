using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Security
{

    /// <summary>
    /// Creadenciales para obtener un access token (y adicionalmente un refresh token)
    /// </summary>
    public class WebApiAuthentication
    {
        public string Username { get; set; } = "";

        public string Password { get; set; } = "";
    }
}
