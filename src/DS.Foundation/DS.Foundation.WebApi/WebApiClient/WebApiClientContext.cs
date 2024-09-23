using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Log;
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

        public HttpClient Client { get; set; } = new HttpClient();

        public WebApiClientContext()
        {
            this.Client.Timeout = new TimeSpan(this.ClientTimeOutInTicks);
        }

        public WebApiClientContext Clone()
        {
            var clone = new WebApiClientContext
            {
                //Usuario = this.Usuario,
                BaseUrl = this.BaseUrl,
                Authentication = this.Authentication,
                Authorization = this.Authorization,
                Logger = this.Logger,
                LogLevel = this.LogLevel,
                ClientTimeOutInTicks = this.ClientTimeOutInTicks
            };

            return clone;
        }
    }
}
