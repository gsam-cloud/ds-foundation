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
using System.Threading.Channels;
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
        /// Especifica el metodo de autenticación contra el microservico
        /// </summary>
        public WebApiAuthentication Authentication { get; set; } = null!;

        /// <summary>
        /// Especifica el metodo de autorización contra el microservicio
        /// </summary>
        public WebApiAuthorization Authorization { get; set; } = null!;


        /// <summary>
        /// Almacena estadisticas de ejecución de las llamadas a los endpoints.
        /// </summary>
        public List<WebApiStatistic> WebApiStatistics { get; set; } = new List<WebApiStatistic>();

        /// <summary>
        /// Esto contiene información para el usuario.
        /// </summary>
        public List<WebApiMessage> WebApiMessages { get; set; } = new List<WebApiMessage>();

        public WebApiClientContext(int timeout = 360) : base(timeout)
        {

        }

        public WebApiClientContext Clone()
        {
            var clone = new WebApiClientContext(_timeout);
            clone.BaseUrl = this.BaseUrl;
            clone.Authentication = this.Authentication;
            clone.Authorization = this.Authorization;
            clone.Authorizer = this.Authorizer;
            clone.Logger = this.Logger;
            clone.LogLevel = this.LogLevel;
            clone.ApiCode = this.ApiCode;
            clone.BagContainer = this.BagContainer;
            clone.WebApiMessages = this.WebApiMessages;
            clone.WebApiStatistics = this.WebApiStatistics;

            return clone;
        }
    }
}
