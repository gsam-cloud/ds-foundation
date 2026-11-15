using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Log;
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

        [Obsolete("Use ExecuteAsync.")]
        public virtual TResponse Execute(string endpoint, string method = "POST", object body = null)
        {
            return SendAsJson(endpoint, method, body);
        }

        public virtual Task<TResponse> ExecuteAsync(
            string endpoint,
            string method = "POST",
            object body = null,
            CancellationToken cancellationToken = default)
        {
            return SendAsJsonAsync(endpoint, method, body, cancellationToken);
        }

        [Obsolete("Use SendAsJsonAsync.")]
        public override TResponse SendAsJson(string endpoint, string method = "GET", object body = null)
        {
            return SendAsJsonAsync(endpoint, method, body, CancellationToken.None)
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        public override async Task<TResponse> SendAsJsonAsync(
            WebApiRequest webApiRequest,
            CancellationToken cancellation)
        {
            return await DeserializeResponseAsync(
                webApiRequest.Segment,
                new HttpMethod(webApiRequest.Method.ToUpperInvariant()),
                webApiRequest.Data,
                webApiRequest.MediaType,
                cancellation).ConfigureAwait(false);
        }

        public override async Task<TResponse> SendAsJsonAsync(
            string endpoint,
            string method = "GET",
            object body = null,
            CancellationToken cancellation = default)
        {
            return await DeserializeResponseAsync(
                endpoint,
                new HttpMethod(method.ToUpperInvariant()),
                body,
                "application/json",
                cancellation).ConfigureAwait(false);
        }

        private async Task<TResponse> DeserializeResponseAsync(
            string endpoint,
            HttpMethod httpMethod,
            object body,
            string contentType,
            CancellationToken cancellationToken)
        {
            var (content, httpResponse) = await InternalExecuteAsync(
                endpoint,
                httpMethod,
                body,
                contentType,
                cancellationToken).ConfigureAwait(false);

            if (httpResponse != null)
            {
                DoBeforeDeserialization(httpResponse);
            }

            var response = JsonSerializer.Deserialize<TResponse>(content);

            DoAfterDeserialization(response);

            var datosFiltrados = FiltrarDatos(response);
            return CurarDatos(datosFiltrados);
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


        [Obsolete("Use InternalExecuteAsync.")]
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

                if (context.Authentication != null && AuthorizationRenewal.NeedsRenewal(context.Authorization, context.TimeProvider))
                {
                    var authorization = AuthorizationRenewal.Authorize(context.Authorizer, context.Authentication, "Authentication");
                    if (authorization != null)
                    {
                        context.Authorization = authorization;
                    }
                }

                if (context.Authorization != null)
                {
                    FillAuthorization(httpRequest);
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

                AddResponseToBag(endpoint, httpResponse);
                content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();
                evento.HttpResponseBody = content;
                this.context.Logger.TryInformation(evento);

                return (content, httpResponse);
            }
            catch (Exception ex)
            {
                this.context.Logger.TryError(evento, ex);
                return (content, httpResponse);
            }
        }

        /// <summary>
        /// Stores the response under <c>{UTC ticks}|{endpoint}</c>; the ticks are increased when two responses arrive in the same tick.
        /// </summary>
        private void AddResponseToBag(string endpoint, HttpResponseMessage httpResponse)
        {
            var bag = this.context.BagContainer;
            lock (bag)
            {
                var ticks = this.context.TimeProvider.GetUtcNow().UtcTicks;
                while (bag.ContainsKey($"{ticks}|{endpoint}"))
                {
                    ticks++;
                }
                bag.Add($"{ticks}|{endpoint}", httpResponse);
            }
        }

    }
}
