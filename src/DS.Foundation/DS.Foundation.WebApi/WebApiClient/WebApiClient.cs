using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Log;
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

namespace DS.Foundation.WebApi.Client
{
    public class WebApiClient<TResponse> : WebApiConsumer<TResponse>
    {
        public WebApiClient(WebApiClientContext context) : base(context)
        {
            DoInitialization();
        }

        protected WebApiClientContext GetContext()
        {
            return (WebApiClientContext)this.context;
        }

        /// <summary>
        /// Se ejecuta al inicializar el webapi client despues del constructor y antes del execute
        /// </summary>
        protected virtual void DoInitialization()
        {

        }

        /// <summary>
        /// Sirve para modificar un encabezado estandard por uno custom en caso que sea necesario. 
        /// Tambien se podría modificar la url agregando querystring
        /// </summary>
        /// <param name="req"></param>
        protected virtual void DoBeforeExecute(HttpRequestMessage req)
        {

        }

        /// <summary>
        /// Se invoca tras obtener la respuesta HTTP y leer el cuerpo como texto (antes de <see cref="JsonSerializer.Deserialize{TValue}(string)"/>).
        /// Sirve para corregir irregularidades en el json o inspeccionar cabeceras/estado. Nota: el contenido de <paramref name="httpResponse"/> puede estar ya leído.
        /// </summary>
        /// <param name="httpResponse">Respuesta recibida; no es null cuando la petición completó antes de deserializar.</param>
        protected virtual void DoBeforeDeserialization(HttpResponseMessage httpResponse)
        {

        }

        protected virtual void DoAfterDeserialization(TResponse data)
        {

        }

        protected virtual void DoAfterExecute(HttpResponseMessage httpResponse)
        {

        }

        protected virtual TResponse CurarDatos(TResponse data)
        {
            return data;
        }

        protected virtual TResponse FiltrarDatos(TResponse data)
        {
            return data;
        }

        public virtual TResponse Execute(string endpoint, string method = "POST", object body = null)
        {
            return SendAsJson(endpoint, method, body);
        }

        public override TResponse SendAsJson(string endpoint, string method = "GET", object body = null)
        {
            HttpMethod httpMethod = new HttpMethod(method.ToUpperInvariant());

            var (content, httpResponse) = InternalExecuteAsync(
                    endpoint,
                    httpMethod,
                    body,
                    "application/json",
                    CancellationToken.None)
                .GetAwaiter().GetResult();

            if (httpResponse != null)
            {
                DoBeforeDeserialization(httpResponse);
            }

            var response = JsonSerializer.Deserialize<TResponse>(content);

            DoAfterDeserialization(response);

            var datosFiltrados = FiltrarDatos(response);
            var datosCurados = CurarDatos(datosFiltrados);

            return datosCurados;
        }

        protected override void FillAuthorization(HttpRequestMessage request)
        {
            var context = this.GetContext();
            if (context.Authorization.Type.ToUpperInvariant() == "BEARER")
            {
                request.Headers.Add("Authorization", "Bearer " + context.Authorization.AccessToken);
            }
            else
            {
                request.Headers.Add(context.Authorization.Key, context.Authorization.AccessToken);
            }
        }


        protected string InternalExecute(string endpoint, HttpMethod method, object param = null, string content_type = "application/json")
        {
            return InternalExecuteAsync(endpoint, method, param, content_type, CancellationToken.None)
                .GetAwaiter().GetResult().Content;
        }

        private async Task<(string Content, HttpResponseMessage HttpResponse)> InternalExecuteAsync(
            string endpoint,
            HttpMethod method,
            object param = null,
            string content_type = "application/json",
            CancellationToken cancellationToken = default)
        {
            string content = null;
            HttpResponseMessage httpResponse = null;
            var evento = new WebApiLogEvent();
            var context = GetContext();

            try
            {
                var client = context.Client;
                var endpointFullname = this.context.BaseUrl + endpoint;
                var httpRequest = new HttpRequestMessage(method, endpointFullname);

                if (context.Authorization != null)
                {
                    FillAuthorization(httpRequest);
                }
                else
                {
                    if (context.Authentication != null)
                    {
                        var authData = context.Authorizer.Authorize(
                            context.Authentication.Username,
                            context.Authentication.Password);

                        context.Authorization = new Security.WebApiAuthorization();
                        context.Authorization.Key = "Authentication";
                        context.Authorization.Type = "Bearer";
                        context.Authorization.AccessToken = authData.AccessToken;
                        context.Authorization.RefreshToken = authData.RefreshToken;

                        FillAuthorization(httpRequest);
                    }
                }

                if (param != null)
                {
                    SetContent(httpRequest, param, content_type);
                }

                DoBeforeExecute(httpRequest);

                evento.BaseUrl = this.context.BaseUrl;
                evento.EndPoint = endpoint;
                evento.HttpRequestMethod = method.ToString();
                evento.HttpRequestHeader = httpRequest.Headers.ToString();
                evento.HttpRequestBody = httpRequest.Content?.ToString();

                httpResponse = await client.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);

                DoAfterExecute(httpResponse);

                var ticks = DateTime.UtcNow.Ticks;
                var bagItemKey = $"{ticks}|{endpoint}";
                this.context.BagContainer.Add(bagItemKey, httpResponse);
                content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();
                evento.HttpResponseBody = content;
                this.context.Logger.Information(evento);

                return (content, httpResponse);
            }
            catch (Exception ex)
            {
                this.context.Logger.Error(evento, ex);
                return (content, httpResponse);
            }
        }

    }
}
