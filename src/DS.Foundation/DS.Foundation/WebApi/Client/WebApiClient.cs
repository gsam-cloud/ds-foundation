using RestSharp;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;
using DS.Foundation.WebApi.Surface.Contracts;
using DS.Foundation.WebApi.Client.Auth;
using DS.Foundation.WebApi.Client.Log;

namespace DS.Foundation.WebApi.Client
{

    /// <summary>
    /// Esta clase se utilliza para acceder a una webapi de forma genérica.
    /// 
    /// Debido al uso del tipo generérico TData, se ve limitada unicamente a ese tipo (utilizado como DTO)
    /// por tal motivo funciona como un patrón repository.
    /// 
    /// Una posible evolución de esta clase sería SimpleEndpointGroup,
    /// para pasar a llamar WebApiClient a un factory de SimpleEndpointGroups
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class WebApiClient<TResponse>
    {
        protected const string LAYER = "WebApiClient";

        protected WebApiClientContext context;
        protected IWebApiAuthorizer authorizer;
        protected HttpStatusCode ResponseStatusCode = HttpStatusCode.InternalServerError;
        protected ResponseStatus ResponseStatus = ResponseStatus.Error;
        protected string ResponseContent { get; private set; } = "";
        protected List<string> warnings { get; set; } = new List<string>(0);
        protected List<string> errors { get; set; } = new List<string>(0);

        public WebApiClient(WebApiClientContext context)
        {
            this.context = context;
            this.authorizer = new WebApiNopAuthorizer();
        }

        public WebApiClient(WebApiClientContext context, IWebApiAuthorizer authorizer)
        {
            this.context = context;
            this.authorizer = authorizer;
        }

        protected virtual void DoInitialization()
        {

        }

        protected virtual void DoAfterExecute(IRestResponse<TResponse> resp)
        {

        }

        protected virtual void DoBeforeDeserialization(IRestResponse resp)
        {

        }

        protected TResponse InternalExecute(string endpoint = "", Method method = Method.GET, object param = null)
        {
            TResponse response = default;

            try
            {
                var client = new RestClient(this.context.BaseUrl);
                client.Timeout = context.ClientTimeOut * 1000;

                var request = new RestRequest(endpoint, method);
                this.authorizer.FillRequest(request);
                if (param != null) request.AddJsonBody(param);

                DoBeforeExecute(request);

                request.OnBeforeDeserialization =
                    resp =>
                    {
                        this.DoBeforeDeserialization(resp);
                    };

                var timeMeasure = new Stopwatch();
                timeMeasure.Start();

                var requestTask = client.ExecuteAsync<TResponse>(request);
                var responseTask = requestTask.ContinueWith((t) =>
                {
                    var statusCode = t.Result.StatusCode;
                    var responseStatus = t.Result.ResponseStatus;
                    var responseContent = t.Result.Content;
                    timeMeasure.Stop();
                    var duration = Convert.ToInt32(timeMeasure.Elapsed.TotalMilliseconds);
                    context.WebApiStatistics.Add(new WebApiStatistic() { Duration = duration, Endpoint = endpoint });

                    DoAfterExecute(t.Result);

                    try
                    {
                        response = t.Result.Data;
                        if (statusCode == HttpStatusCode.OK)
                        {
                            if (t.Result.ResponseStatus == ResponseStatus.Completed)
                            {


                                this.LogInformation(string.Format("{0}: respuesta recibida", this.context.ApiName), duration, request, t.Result);
                            }
                            else
                            {
                                var errMsg = string.Format(
                                    "{0}: respuesta recibida,  {1}: {2}",
                                    this.context.ApiName,
                                    t.Result.ResponseStatus.ToString(), t.Result.ErrorMessage);

                                var error = new WebApiErrorMessage(LAYER, null, endpoint);
                                error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                                context.WebApiMessages.Add(error);
                                this.LogError(errMsg, null, duration, request, t.Result);
                            }
                        }
                        else
                        {
                            if ((int)statusCode == 429 && context.HandleTooManyRequests)
                            {
                                //cuando el statucCode es 429 y la integracion maneja la respuesta de sigma
                                //no mostrar error para evita que se llene el log.
                            }
                            else
                            {
                                var errMsg = string.Format(
                                    "{0}: respuesta con error {1} ({2})",
                                    this.context.ApiName,
                                    t.Result.Content,
                                    t.Result.ErrorMessage);

                                var error = new WebApiErrorMessage(LAYER, null, endpoint);
                                error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                                context.WebApiMessages.Add(error);
                                this.LogError(errMsg, null, duration, request, t.Result);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = string.Format("error procesando respuesta {0}", this.context.ApiName);
                        var exMsg = string.Format("{0} | {1}", msg, ex.Message);
                        var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                        error.Message = exMsg;
                        context.WebApiMessages.Add(error);
                        this.LogError(msg, ex, duration, request, t.Result);
                    }

                    this.ResponseStatusCode = statusCode;
                    this.ResponseStatus = responseStatus;
                    this.ResponseContent = responseContent;

                });

                responseTask.Wait();

            }
            catch (Exception ex)
            {
                var exMsg = string.Format("{0}: request error", this.context.ApiName);
                var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                error.Message = exMsg;
                context.WebApiMessages.Add(error);
                this.LogError(exMsg, ex);
                throw;
            }

            return response;

        }

        public string[] GetWarnings()
        {
            return warnings.ToArray();
        }

        public string[] GetErrors()
        {
            return errors.ToArray();
        }

        protected virtual void DoBeforeExecute(IRestRequest req)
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

        public virtual TResponse Search(string endpoint = "", Method method = Method.GET, object param = null)
        {
            return this.InternalSearch(endpoint, method, param);
        }

        public virtual TResponse Get(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var response = this.InternalSearch(endpoint, method, param);
            return response;
        }

        /// <summary>
        /// Este metodo implementa el consumo NO paginado de los endpoints
        /// </summary>
        /// <param name="method"></param>
        /// <returns></returns>
        protected TResponse InternalSearch(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var datos = InternalExecute(endpoint, method, param);
            var datosFiltrados = FiltrarDatos(datos);
            var datosCurados = CurarDatos(datosFiltrados);
            return datosCurados;
        }

        protected void LogInformation(string message, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            if (this.context.LogLevel > (int)WebApiLogLevelEnum.SinLogging)
            {
                var logMessage = CreateLogEvent(message, duration, request, response, additionalLogInfo);
                this.context.Logger.Information(logMessage);
            }
        }

        protected void LogError(string message, Exception ex = null, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            if (this.context.LogLevel > (int)WebApiLogLevelEnum.SinLogging)
            {
                var logExceptionMessage = CreateLogEvent(message, duration, request, response, additionalLogInfo);
                this.context.Logger.Error(logExceptionMessage, ex);
            }
        }

        protected WebApiLogEvent CreateLogEvent(string message, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            var logEvent = new WebApiLogEvent();

            if (this.context.LogLevel >= (int)WebApiLogLevelEnum.DatosMinimos)
            {
                logEvent.CurrentLogLevel = this.context.LogLevel;
                logEvent.Usuario = this.context.Usuario;
                logEvent.Extremo = (request == null) ? "" : request.Resource;
                logEvent.HttpResponseStatusCode = (response == null) ? 0 : (int)response.StatusCode;
                logEvent.Duration = duration;
                logEvent.Contenido = message;

                if (additionalLogInfo != null)
                {

                }

                if (this.context.LogLevel >= (int)WebApiLogLevelEnum.DatosExceptoPayload)
                {
                    //agregar datos nivel 2
                    logEvent.Url = this.context.BaseUrl;

                    if (request != null)
                    {
                        logEvent.HttpRequestMethod = request.Method.ToString();
                        logEvent.HttpRequestHeader = string.Empty;
                    }

                    if (response != null)
                    {
                        logEvent.HttpResponseStatusDescription = response.StatusDescription;

                        var header = response.Headers
                            .Where(p => p.Type == ParameterType.HttpHeader)
                            .Select(p => string.Format("{0}={1}", p.Name, p.Value))
                            .ToArray();

                        logEvent.HttpResponseHeader = string.Join(";", header);
                    }

                    if (this.context.LogLevel >= (int)WebApiLogLevelEnum.TodosLosDatos)
                    {
                        //agregar datos nivel 3

                        if (request != null)
                        {
                            var body = request.Parameters
                            .Where(p => p.Type == ParameterType.RequestBody)
                            .Select(p => string.Format("{0}={1}", p.Name, p.Value))
                            .ToArray();

                            var requestContent = string.Join(";", body);
                            logEvent.HttpRequestBody = requestContent;

                            logEvent.HttpRequestBodySize = requestContent.Length;
                        }

                        if (response != null)
                        {
                            const int maxLength = 1024;
                            var length = response.Content.Length;

                            logEvent.HttpResponseBody =
                                response.Content.Substring(0, length > maxLength ? maxLength : length);

                            logEvent.HttpResponseBodySize = response.Content.Length;
                        }


                    }
                }

            }

            return logEvent;
        }

        protected void HandleWebApiInformation(IRestClient restClient, IRestRequest request, IRestResponse response, AdditionalLogInfo additionalLogInfo)
        {
            var webApiInfo = WebApiInformationBuilder(restClient, request, response);

            //todo: usar additionalLogInfo
        }


        private WebApiInformation WebApiInformationBuilder(IRestClient restClient, IRestRequest request, IRestResponse response)
        {
            var webApiInfo = new WebApiInformation();
            webApiInfo.Url = restClient.BaseUrl.ToString() + request.Resource;

            var body = request.Parameters
                            .Where(p => p.Type == ParameterType.RequestBody)
                            .Select(p => $"{p.Value}");

            webApiInfo.RequestBody = string.Join(";", body);

            if (response != null)
            {
                webApiInfo.Url = response.ResponseUri.ToString();
                webApiInfo.ResponseStatusCode = $"{(int)response.StatusCode}: {response.StatusCode}";
                webApiInfo.ResponseBody = response.Content;
            }

            return webApiInfo;
        }


        /// <summary>
        /// Toma como origen un string al cual considera un JSON bien formado, realiza la deserializacion sobre 
        /// la cual aplica una seleccion de los tokens que cumplan con la condicion de igualdad en la propiedad 
        /// indicada con el valor indicado.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="property"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected string AllowByJsonPathWhen(string content, string property, string value)
        {
            JArray array = Newtonsoft.Json.Linq.JArray.Parse(content);
            var tokens = AllowByJsonPathWhen(array, property, value);
            return ConvertToJSON(tokens);
        }

        protected IEnumerable<JToken> AllowByJsonPathWhen(JArray array, string property, string value)
        {
            IEnumerable<JToken> tokens = new List<JToken>();

            if (array.Count > 0)
            {
                //primero intenta asumiendo que el campo es de tipo string
                tokens = array.SelectTokens("$.[?(@." + property + "=='" + value + "')]");
            }

            //si no se seleccionan tokenks en el primer intento, entonces
            if (array.Count > 0 && tokens != null && !tokens.Any())
            {
                //segundo asumir que el campo es de tipo boolean o nulo
                tokens = array.SelectTokens("$.[?(@." + property + "==" + value + ")]");
            }

            return tokens;
        }


        protected string ConvertToJSON(IEnumerable<JToken> tokens)
        {
            var sb = new StringBuilder();
            using (StringWriter sw = new StringWriter(sb))
            {
                using (JsonWriter writer = new JsonTextWriter(sw))
                {
                    writer.Formatting = Newtonsoft.Json.Formatting.None;
                    writer.WriteStartArray();
                    foreach (var t in tokens)
                    {
                        t.WriteTo(writer);
                    }
                    writer.WriteEndArray();
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Toma como origen un string al cual considera un JSON bien formado, realiza la deserializacion sobre 
        /// la cual aplica varias seleccion de los tokens que cumplan con todas las expresiones indicadas por parametro
        /// </summary>
        /// <param name="content"></param>
        /// <param name="expressions">Lista de JsonPathExpressions</param>
        /// <returns></returns>
        protected string ApplyJsonPathExpressions(string content, IEnumerable<JsonPathExpression> expressions)
        {
            Newtonsoft.Json.Linq.JArray tokens = Newtonsoft.Json.Linq.JArray.Parse(content);
            foreach (var exp in expressions)
            {
                exp.Value = exp.IsValueString ? string.Format("'{0}'", exp.Value) : exp.Value;

                string path = string.Format("$.[?(@.{0}{1}{2})]", exp.Property, exp.Comparer, exp.Value);
                var selectedTokens = tokens.SelectTokens(path);

                tokens.Clear();
                tokens.Add(selectedTokens);
            }

            StringBuilder sb = new StringBuilder();
            using (StringWriter sw = new StringWriter(sb))
            {
                using (JsonWriter writer = new JsonTextWriter(sw))
                {
                    writer.Formatting = Newtonsoft.Json.Formatting.None;
                    writer.WriteStartArray();
                    foreach (var t in tokens)
                    {
                        t.WriteTo(writer);
                    }
                    writer.WriteEndArray();
                }
            }

            return sb.ToString();
        }

    }

}
