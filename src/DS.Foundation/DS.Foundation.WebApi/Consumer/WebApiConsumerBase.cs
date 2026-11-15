using DS.Foundation.WebApi.Logger;
using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Consumer
{
    /// <summary>
    /// WebApiConsumer es una clase especializada en consumir endpoints utilizando la interfaz IHttpClient
    /// </summary>
    /// <remarks>
    /// No realiza serializacion de los datos a enviar, en caso de ser necesario se deberá implementar en una subclase.
    /// No realiza deserialización de los datos recibidos, en caso de ser necesario se deberá implementar en una subclase.
    /// 
    /// </remarks>
    /// <see cref="https://learn.microsoft.com/es-es/dotnet/fundamentals/runtime-libraries/system-net-http-httpclient"/>
    public class WebApiConsumerBase
    {
        protected WebApiConsumerContext context;

        public WebApiConsumerBase(WebApiConsumerContext context)
        {
            this.context = context;
        }

        [Obsolete("Use SendAsync. Synchronous Send blocks the thread and can deadlock when a SynchronizationContext is present.")]
        public HttpResponseMessage Send(WebApiRequest request)
        {
            return SendAsync(request, CancellationToken.None).GetAwaiter().GetResult();
        }
        public async Task<HttpResponseMessage> SendAsync(
            WebApiRequest request,
            CancellationToken cancellation)
        {
            var httpRequest = new HttpRequestMessage(
                new HttpMethod(request.Method),
                string.Format("{0}{1}", this.context.BaseUrl, request.Segment));

            RenewAuthorizationIfNeeded();
            if (this.context.BagContainer.ContainsKey("Authorization"))
            {
                FillAuthorization(httpRequest);
            }

            SetContent(httpRequest, request.Data, request.MediaType);

            var evento = new WebApiLogEvent();
            HttpResponseMessage httpResponse = null;
            try
            {
                evento.BaseUrl = this.context.BaseUrl;
                evento.TenantCode =
                    this.context.Parameters.ContainsKey("TENANT-CODE") ?
                    this.context.Parameters["TENANT-CODE"] : "";
                evento.EndPoint = request.Segment;
                evento.HttpRequestMethod = request.Method.ToString();
                evento.HttpRequestHeader = httpRequest.Headers.ToString();
                if (httpRequest.Content != null)
                {
                    evento.HttpRequestBody = await httpRequest.Content.ReadAsStringAsync().ConfigureAwait(false);
                }

                //envio de la peticion al cliente
                httpResponse = await this.context.Client.SendAsync(httpRequest, cancellation).ConfigureAwait(false);

                var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                evento.HttpResponseBody = content;
                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();

                this.context.Logger.TryInformation(evento);

                if (this.context.KeepSendRecords)
                {
                    var id = this.context.GetNextSendId();
                    var record = new SendRecord() { Key = $"SR-{id}" };
                    record.HttRequest = httpRequest;
                    record.HttpResponse = httpResponse;

                    lock (this.context.BagContainer)
                    {
                        this.context.BagContainer.Add(record.Key, record);
                    }
                }
            }
            catch (Exception ex)
            {
                this.context.Logger.TryError(evento, ex);
                throw;
            }
            return httpResponse;
        }

        /// <summary>
        /// With credentials in <c>BagContainer["Authentication"]</c>, obtains a token when there is none or the current one expired.
        /// An empty token is not stored, so the next request tries again.
        /// </summary>
        private void RenewAuthorizationIfNeeded()
        {
            var bag = this.context.BagContainer;
            object current;
            object credentials;
            lock (bag)
            {
                bag.TryGetValue("Authorization", out current);
                if (!bag.TryGetValue("Authentication", out credentials))
                {
                    return;
                }
            }

            if (current != null && !(current is WebApiAuthorization))
            {
                return;
            }

            if (!AuthorizationRenewal.NeedsRenewal((WebApiAuthorization)current, this.context.TimeProvider))
            {
                return;
            }

            var authorization = AuthorizationRenewal.Authorize(this.context.Authorizer, (WebApiAuthentication)credentials, "Authorization");
            if (authorization != null)
            {
                lock (bag)
                {
                    bag["Authorization"] = authorization;
                }
            }
        }

        protected virtual void FillAuthorization(HttpRequestMessage request)
        {
            var authorization = (WebApiAuthorization)this.context.BagContainer["Authorization"];

            if (authorization.Type.ToUpperInvariant() == "BEARER")
            {
                request.Headers.Add(authorization.Key, "Bearer " + authorization.AccessToken);
            }
            else
            {
                request.Headers.Add(authorization.Key, authorization.AccessToken);
            }
        }
        protected virtual void SetContent(HttpRequestMessage httpRequest, object data, string mediaType)
        {
            var content = "";
            if (data != null)
            {
                content = JsonSerializer.Serialize(data);
            }
            httpRequest.Content = new StringContent(content, System.Text.Encoding.UTF8, mediaType);
        }

        public SendRecord GetLastSendRecord()
        {
            var items = this.context.BagContainer.Where(x => x.Key.StartsWith("SR")).ToList();
            if (items.Count() == 0)
            {
                return null;
            }
            else
            {
                return (SendRecord)items.Last().Value;
            }
        }
    }
}
