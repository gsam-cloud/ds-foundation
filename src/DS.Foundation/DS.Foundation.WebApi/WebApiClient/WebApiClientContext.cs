using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Http;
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

        public IHttpClient Client { get; set; } = new SmartHttpClient();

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
