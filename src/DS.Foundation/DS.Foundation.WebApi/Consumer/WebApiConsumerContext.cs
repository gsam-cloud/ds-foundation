using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Http;
using DS.Foundation.WebApi.Log;
using DS.Foundation.WebApi.Logger;
using DS.Foundation.WebApi.Security;
using System.Collections.Generic;
using System.Threading;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiConsumerContext
    {
        private SpinLock _spinlock = new SpinLock();
        private long _id = 0;
        public long GetNextSendId()
        {
            bool lockTaken = false;
            try
            {
                _spinlock.Enter(ref lockTaken);
                _id = _id + 1;
                return _id;
            }
            finally
            {
                if (lockTaken) _spinlock.Exit(false);
            }
        }

        internal void ContinueSendIdsFrom(WebApiConsumerContext other)
        {
            Interlocked.Exchange(ref _id, Interlocked.Read(ref other._id));
        }

        protected int _timeout;

        public WebApiConsumerContext(int timeout = 360)
        {
            _timeout = timeout;
        }

        /// <summary>
        /// Identifica la Api que se está consumiendo
        /// </summary>
        public string ApiCode { get; set; } = "";

        /// <summary>
        /// Parametros generales de contexto que se envian a todos los endpoints
        /// </summary>
        public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// Instancia unica del cliente http
        /// </summary>
        private IHttpClient _client = null;

        /// <summary>
        /// Cliente HTTP que realizar la interacción reutilizando la conexión HTTP/2 establecida.
        /// </summary>
        public IHttpClient Client
        {
            get 
            {
                if (_client == null)
                {
                    _client = new SimpleHttpClient(_timeout);
                }
                return _client;
            }
        }

        /// <summary>
        /// Url base del microservicio al que se está accediendo
        /// </summary>
        public string BaseUrl { get; set; } = "";

        /// <summary>
        /// WebApiAuthorizer que sabe cómo interpretar los datos de Autenticación para generar los datos de Autorización.
        /// </summary>
        public IWebApiAuthorizer Authorizer { get; set; } = null;

        /// <summary>
        /// Un logger interno que si existe se puede implementar el envio de información de log a diversos destinos
        /// </summary>
        public IWebApiLogger Logger { get; set; } = new NopWebApiLogger();

        /// <summary>
        /// Clock used to compute and check access token expiration. Defaults to <see cref="System.TimeProvider.System"/>.
        /// </summary>
        public System.TimeProvider TimeProvider { get; set; } = System.TimeProvider.System;

        /// <summary>
        /// Especifica el nivel de log a partir del cual loggea información
        /// </summary>
        public int LogLevel { get; set; }

        /// <summary>
        /// Bolsa donde se guardan las respuestas de las llamadas a los endpoints, 
        /// tambien sirve para almacenar información adicional
        /// </summary>
        public Dictionary<string, object> BagContainer { get; set; } = new Dictionary<string, object>();

        public bool KeepSendRecords { get; set; } = false;
        public bool KeepDataRecords { get; set; } = false;
    }
}
