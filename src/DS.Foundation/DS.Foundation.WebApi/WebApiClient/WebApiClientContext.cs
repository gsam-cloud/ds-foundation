using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Http;
using DS.Foundation.WebApi.Log;
using DS.Foundation.WebApi.Security;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client
{
    public class WebApiClientContext : WebApiConsumerContext
    {
        //public bool HandleTooManyRequests { get; set; }
        //public bool ConsumirConPaginacion { get; set; }
        //public string Usuario { get; set; } = "";
        //public Dictionary<string, List<WebApiInformation>> WebApiInformationDic { get; set; } = new Dictionary<string, List<WebApiInformation>>();

        /// <summary>
        /// Establece el tiempo de espera antes de abortar la conexión
        /// </summary>
        public long ClientTimeOutInTicks { get; set; } = 30 * 10000000;

        /// <summary>
        /// Url base del microservicio de seguridad
        /// </summary>
        public string SecurityBaseUrl { get; set; } = "";

        /// <summary>
        /// Especifica el metodo de autenticación contra el microservico
        /// </summary>
        public WebApiAuthentication Authentication { get; set; } = null!;

        /// <summary>
        /// WebApiAuthorizer que sabe cómo interpretar los datos de Autenticación para generar los datos de Autorización.
        /// </summary>
        public IWebApiAuthorizer Authorizer { get; set; } = null!;

        /// <summary>
        /// Almacena estadisticas de ejecución de las llamadas a los endpoints.
        /// </summary>
        public List<WebApiStatistic> WebApiStatistics { get; set; } = new List<WebApiStatistic>();

        /// <summary>
        /// Esto contiene información para el usuario.
        /// </summary>
        public List<WebApiMessage> WebApiMessages { get; set; } = new List<WebApiMessage>();

        public WebApiClientContext()
        {
            this.Client.Timeout = new TimeSpan(this.ClientTimeOutInTicks);
        }

        public WebApiClientContext Clone()
        {
            var clone = new WebApiClientContext
            {
                Client = this.Client,
                BaseUrl = this.BaseUrl,
                Authentication = this.Authentication,
                Authorization = this.Authorization,
                Authorizer = this.Authorizer,
                Logger = this.Logger,
                LogLevel = this.LogLevel,
                ClientTimeOutInTicks = this.ClientTimeOutInTicks,
                ApiCode = this.ApiCode,
                ApiName = this.ApiName, 
                BagContainer = this.BagContainer,
                SecurityBaseUrl = this.SecurityBaseUrl,
                WebApiMessages = this.WebApiMessages,
                WebApiStatistics = this.WebApiStatistics,               
            };

            return clone;
        }
    }
}
