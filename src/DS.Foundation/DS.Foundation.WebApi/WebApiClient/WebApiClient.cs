using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Log;
using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Security;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        /// Sirve para corregir irregularidades en el json para que se pueda deserializar correctamente.
        /// </summary>
        /// <param name="resp"></param>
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

        public virtual TResponse Execute(string endpoint, string method = "POST", object body = null!)
        {
            return SendAsJson(endpoint, method, body);
        }

        public override TResponse SendAsJson(string endpoint, string method = "GET", object body = null!)
        {
            HttpMethod httpMethod = new HttpMethod(method.ToUpperInvariant());

            var content = InternalExecute(endpoint, httpMethod, body);
            var response = JsonSerializer.Deserialize<TResponse>(content)!;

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


        protected string InternalExecute(string endpoint, HttpMethod method, object param = null!, string content_type = "application/json")
        {
            string content = null!;
            var evento = new WebApiLogEvent();
            var context = GetContext();

            try
            {
                //var client = new RestClient(this.context.BaseUrl);
                //client.Timeout = context.ClientTimeOut * 1000;
                //var request = new RestRequest(endpoint, method
                var client = context.Client;
                var endpointFullname = this.context.BaseUrl + endpoint;
                var httpRequest = new HttpRequestMessage(method, endpointFullname);

                //si tengo los datos de autorizacion los uso en el request actual
                if (context.Authorization != null)
                {
                    FillAuthorization(httpRequest);
                }
                else
                {
                    //si tengo los datos de autenticacion, entonces genero los de authorizacion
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

                //TODO: Metrics

                //Loading event data
                evento.BaseUrl = this.context.BaseUrl;
                evento.EndPoint = endpoint;
                evento.HttpRequestMethod = method.ToString();
                evento.HttpRequestHeader = httpRequest.Headers.ToString();
                evento.HttpRequestBody = httpRequest.Content?.ToString()!;

                var httpResponse = client.Send(httpRequest);

                DoAfterExecute(httpResponse);

                var ticks = DateTime.UtcNow.Ticks;
                var bagItemKey = $"{ticks}|{endpoint}";
                this.context.BagContainer.Add(bagItemKey, httpResponse);
                content = httpResponse.Content.ReadAsStringAsync().Result;

                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();
                evento.HttpResponseBody = content;
                this.context.Logger.Information(evento);

                return content;


                //          

                //    DoBeforeExecute(request);

                //    request.OnBeforeDeserialization =
                //        resp =>
                //        {
                //            this.DoBeforeDeserialization(resp);
                //        };

                //    var timeMeasure = new Stopwatch();
                //    timeMeasure.Start();

                //    var requestTask = client.ExecuteAsync<TResponse>(request);
                //    var responseTask = requestTask.ContinueWith((t) =>
                //    {
                //        var statusCode = t.Result.StatusCode;
                //        var responseStatus = t.Result.ResponseStatus;
                //        var responseContent = t.Result.Content;
                //        timeMeasure.Stop();
                //        var duration = Convert.ToInt32(timeMeasure.Elapsed.TotalMilliseconds);
                //        context.WebApiStatistics.Add(new WebApiStatistic() { Duration = duration, Endpoint = endpoint });

                //        DoAfterExecute(t.Result);

                //        try
                //        {
                //            response = t.Result.Data;
                //            if (statusCode == HttpStatusCode.OK)
                //            {
                //                if (t.Result.ResponseStatus == ResponseStatus.Completed)
                //                {


                //                    this.LogInformation(string.Format("{0}: respuesta recibida", this.context.ApiName), duration, request, t.Result);
                //                }
                //                else
                //                {
                //                    var errMsg = string.Format(
                //                        "{0}: respuesta recibida,  {1}: {2}",
                //                        this.context.ApiName,
                //                        t.Result.ResponseStatus.ToString(), t.Result.ErrorMessage);

                //                    var error = new WebApiErrorMessage(LAYER, null, endpoint);
                //                    error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                //                    context.WebApiMessages.Add(error);
                //                    this.LogError(errMsg, null, duration, request, t.Result);
                //                }
                //            }
                //            else
                //            {
                //                if ((int)statusCode == 429 && context.HandleTooManyRequests)
                //                {
                //                    //cuando el statucCode es 429 y la integracion maneja la respuesta de sigma
                //                    //no mostrar error para evita que se llene el log.
                //                }
                //                else
                //                {
                //                    var errMsg = string.Format(
                //                        "{0}: respuesta con error {1} ({2})",
                //                        this.context.ApiName,
                //                        t.Result.Content,
                //                        t.Result.ErrorMessage);

                //                    var error = new WebApiErrorMessage(LAYER, null, endpoint);
                //                    error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                //                    context.WebApiMessages.Add(error);
                //                    this.LogError(errMsg, null, duration, request, t.Result);
                //                }
                //            }
                //        }
                //        catch (Exception ex)
                //        {
                //            var msg = string.Format("error procesando respuesta {0}", this.context.ApiName);
                //            var exMsg = string.Format("{0} | {1}", msg, ex.Message);
                //            var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                //            error.Message = exMsg;
                //            context.WebApiMessages.Add(error);
                //            this.LogError(msg, ex, duration, request, t.Result);
                //        }

                //        this.ResponseStatusCode = statusCode;
                //        this.ResponseStatus = responseStatus;
                //        this.ResponseContent = responseContent;

                //    });

                //responseTask.Wait();

            }
            catch (Exception ex)
            {
                this.context.Logger.Error(evento, ex);
                return content;
            }
        }

    }
}
