using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Log;
using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Security;
using Newtonsoft.Json.Linq;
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
    public class WebApiClient<TResponse>
    {
        protected readonly WebApiClientContext context;
        public WebApiClient(WebApiClientContext context)
        {
            this.context = context;

            DoInitialization();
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

        protected virtual void FillAuthorization(HttpRequestMessage request)
        {
            if (this.context.Authorization.Type.ToUpperInvariant() == "BEARER")
            {
                request.Headers.Add("Authorization", "Bearer " + this.context.Authorization.AccessToken);
            }
            else
            {
                request.Headers.Add(this.context.Authorization.Key, this.context.Authorization.AccessToken);
            }
        }

        protected virtual void SetContent(HttpRequestMessage httpRequest, object param, string content_type)
        {
            var json = JsonSerializer.Serialize(param);
            httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, content_type);
        }

        public virtual TResponse Execute(string endpoint, string method = "POST", object body = null!)
        {
            if (!this.context.SupportedHttpMethods.Contains(method)) {
                throw new ArgumentException(
                    $"HTTP request method '{method}' is not supported."
                    + "\nTo implement a custom HTTP method, use context.SupportedHttpMethods.Add()"
                );
            }

            HttpMethod httpMethod = new HttpMethod(method.ToUpperInvariant());

            var content = InternalExecute(endpoint, httpMethod, body);
            var response = JsonSerializer.Deserialize<TResponse>(content)!;

            DoAfterDeserialization(response);

            var datosFiltrados = FiltrarDatos(response);
            var datosCurados = CurarDatos(datosFiltrados);

            return datosCurados;
        }


        protected string InternalExecute(string endpoint, HttpMethod method, object param = null!, string content_type = "application/json")
        {
            string content = null!;
            var evento = new WebApiLogEvent();

            try
            {
                //var client = new RestClient(this.context.BaseUrl);
                //client.Timeout = context.ClientTimeOut * 1000;
                //var request = new RestRequest(endpoint, method
                var client = new HttpClient();
                var endpointFullname = this.context.BaseUrl + endpoint;
                var httpRequest = new HttpRequestMessage(method, endpointFullname);

                //si tengo los datos de autorizacion los uso en el request actual
                if (this.context.Authorization != null)
                {
                    FillAuthorization(httpRequest);
                }
                else
                {
                    //si tengo los datos de autenticacion, entonces genero los de authorizacion
                    if (this.context.Authentication != null)
                    {
                        var authData = this.context.Authorizer.Authorize(
                            this.context.Authentication.Username, 
                            this.context.Authentication.Password);

                        this.context.Authorization = new Security.WebApiAuthorization();
                        this.context.Authorization.Key = "Authentication";
                        this.context.Authorization.Type = "Bearer";
                        this.context.Authorization.AccessToken = authData.AccessToken;
                        this.context.Authorization.RefreshToken = authData.RefreshToken;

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
                evento.Url = this.context.BaseUrl;
                evento.Extremo = endpoint;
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
