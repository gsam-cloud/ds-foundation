using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options.DataIntegration
{
    public class DataSecurityOptions
    {
        public string AuthorizationType { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public string ApiKeyName { get; set; } = "";
        public string ApiKeyValue { get; set; } = "";
        public string ApiClientId { get; set; } = "";
        public string ApiClientSecret { get; set; } = "";

        /// <summary>
        /// Lista de workspaces a los que tiene acceso el usuario, 
        /// esta lista tambien se utiliza para guardar parametros adicionales.
        /// </summary>
        public List<string> Workspaces { get; set; } = new List<string>();
    }
}
