using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Log;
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

namespace DS.Foundation.WebApi.Client
{
    public class WebApiClient<TResponse>
    {
        private readonly WebApiClientContext context;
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
        protected virtual void DoBeforeDeserialization(HttpResponseMessage resp)
        {

        }

        protected virtual void DoAfterDeserialization(TResponse data)
        {

        }

        protected virtual void DoAfterExecute(TResponse data)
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

        public TResponse Execute(string endpoint, string method = "POST", object body = null!)
        {
            var datos = InternalExecute(endpoint, method, body);
            var datosFiltrados = FiltrarDatos(datos);
            var datosCurados = CurarDatos(datosFiltrados);

            //DoAfterExecute;

            return datosCurados;
        }



        protected TResponse InternalExecute(string endpoint, string method, object param = null!)
        {
            TResponse response = default!;

            try
            {
                //var client = new RestClient(this.context.BaseUrl);
                //client.Timeout = context.ClientTimeOut * 1000;
                //var request = new RestRequest(endpoint, method
                var client = new HttpClient();
                var endpointFullname = this.context.BaseUrl + endpoint;
                HttpMethod httpMethod;

                switch (method.ToUpperInvariant())
                {
                    case "GET":
                        httpMethod = HttpMethod.Get;
                        break;
                    case "POST":
                        httpMethod = HttpMethod.Post;
                        break;
                    case "PUT":
                        httpMethod = HttpMethod.Put;
                        break;
                    case "DELETE":
                        httpMethod = HttpMethod.Delete;
                        break;
                    default:
                        throw new ArgumentException($"HTTP method '{method.ToUpperInvariant()}' is not supported");
                }
                var httpRequest = new HttpRequestMessage(httpMethod, endpointFullname);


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
                        var securityContext = new WebApiClientContext();
                        securityContext.ApiName = "security";
                        securityContext.BaseUrl = this.context.SecuryBaseUrl;

                        var authorizer = new DS.Foundation.WebApi.Authorizer.WebApiBearerAuthorizer(securityContext);
                        var token = authorizer.Authorize(
                            this.context.Authentication.Username, 
                            this.context.Authentication.Password);

                        this.context.Authorization = new Security.WebApiAuthorization();
                        this.context.Authorization.Key = "Authentication";
                        this.context.Authorization.Type = "Bearer";
                        this.context.Authorization.AccessToken = token;
                        this.context.Authorization.RefreshToken = "";

                        FillAuthorization(httpRequest);
                    }
                }

                if (param != null)
                {
                    var json = JsonSerializer.Serialize(param);
                    httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                }

                var httpResponse = client.Send(httpRequest);

                //seguiente hipotetico paso: deserializar la respuesta con JsonSerializer.Deserialize()
                //evento before
                //do
                //event after

                this.context.BagContainer.Add(endpoint, httpResponse);
                var context = httpResponse.Content.ReadAsStringAsync().Result;
                response = JsonSerializer.Deserialize<TResponse>(context)!;

                return response;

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
                //    var exMsg = string.Format("{0}: request error", this.context.ApiName);
                //    var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                //    error.Message = exMsg;
                //    context.WebApiMessages.Add(error);
                //    this.LogError(exMsg, ex);
                //    throw;
            }

            return response;

        }

    }
}
