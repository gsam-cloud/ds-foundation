using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DS.Foundation.WebApi.Client.Auth;
using DS.Foundation.WebApi.Client.Log;

namespace DS.Foundation.WebApi.Client
{
    public class WebApiClientContext
    {
        public string ApiName { get; set; }
        public string Usuario { get; set; }
        public bool ConsumirConPaginacion { get; set; }

        public string BaseUrl { get; set; }

        [Obsolete("Utilizar las propiedades Authentication o Authorization según corresponda.")]
        public string AuthorizationKey { get; set; }

        [Obsolete("Utilizar las propiedades Authentication o Authorization según corresponda.")]
        public string AuthorizationString { get; set; }

        public WebApiAuthentication Authentication { get; set; } = new WebApiAuthentication();
        public WebApiAuthorization Authorization { get; set; } = new WebApiAuthorization();

        public bool HandleTooManyRequests { get; set; }
        public WebApiLogger Logger { get; set; }
        public int LogLevel { get; set; }
        public int ClientTimeOut { get; set; }
        public Dictionary<string, IList> BagContainer { get; set; } = new Dictionary<string, IList>();
        public List<WebApiStatistic> WebApiStatistics { get; set; } = new List<WebApiStatistic>();
        public Dictionary<string, List<WebApiInformation>> WebApiInformationDic { get; set; } = new Dictionary<string, List<WebApiInformation>>();
        public List<WebApiMessage> WebApiMessages { get; set; } = new List<WebApiMessage>();

        public WebApiClientContext Clone()
        {
            var clone = new WebApiClientContext
            {
                Usuario = this.Usuario,
                BaseUrl = this.BaseUrl,
                AuthorizationString = this.AuthorizationString,
                Logger = this.Logger,
                LogLevel = this.LogLevel,
                ClientTimeOut = this.ClientTimeOut
            };

            return clone;
        }
    }
}
