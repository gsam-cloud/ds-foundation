using DS.Foundation.WebApi.Surface.Contracts;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DS.Foundation.WebApi.Clients
{
    public abstract class WebApiIntegrator<TData>
    {
        protected const string LAYER = "WebApiClient";

        protected WebApiIntegratorContext context;

        protected HttpStatusCode ResponseStatusCode = HttpStatusCode.InternalServerError;
        protected ResponseStatus ResponseStatus = ResponseStatus.Error;
        protected string ResponseContent { get; private set; } = "";
        protected List<string> warnings { get; set; }
        protected List<string> errors { get; set; }

        public WebApiIntegrator(WebApiIntegratorContext context)
        {
            this.context = context;
            this.warnings = new List<string>(0);
            this.errors = new List<string>(0);
        }

        protected virtual void DoInitialization()
        {

        }

        protected virtual void DoBeforeExecute(IRestRequest req)
        {

        }

        protected virtual void DoAfterExecute(IRestResponse<ResponseContract<List<TData>>> resp)
        {

        }

        protected virtual void DoBeforeDeserialization(IRestResponse resp)
        {

        }

        protected ResponseContract<List<TData>> InternalExecute(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var result = new ResponseContract<List<TData>>();

            try
            {
                var client = new RestClient(this.context.BaseUrl);
                client.Timeout = context.ClientTimeOut * 1000;
                var request = new RestRequest(endpoint, method);

                if (!string.IsNullOrEmpty(this.context.AuthorizationString))
                {
                    request.AddHeader(this.context.AuthorizationKey, this.context.AuthorizationString);
                }

                if (param != null) request.AddJsonBody(param);

                DoBeforeExecute(request);

                request.OnBeforeDeserialization =
                    resp =>
                    {
                        this.DoBeforeDeserialization(resp);
                    };

                var timeMeasure = new Stopwatch();
                timeMeasure.Start();

                var requestTask = client.ExecuteAsync<ResponseContract<List<TData>>>(request);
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
                        result = t.Result.Data;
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

            return result;
        }

        public string[] GetWarnings()
        {
            return warnings.ToArray();
        }

        public string[] GetErrors()
        {
            return errors.ToArray();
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

    }
}
