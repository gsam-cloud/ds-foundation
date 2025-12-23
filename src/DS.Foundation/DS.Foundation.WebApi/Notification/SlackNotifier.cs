using DS.Foundation.Services.Extensions;
using DS.Foundation.WebApi.Consumer;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Text;
using System.Threading;

namespace DS.Foundation.WebApi.Notification
{
    public class SlackNotifier : ISystemNotifier, IApplicationService
    {
        private readonly SlackOptions _options;
        private readonly ILogger<SlackNotifier> _logger;

        public SlackNotifier(
            IOptionsSnapshot<SlackOptions> options,
            ILogger<SlackNotifier> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        private HttpResponseMessage SendMessageInternal(string message)
        {
            var ctx = new WebApiConsumerContext();
            ctx.BaseUrl = _options.WebhookUrl;
            var sender = new WebApiConsumer(ctx);
            var request = new WebApiRequest();
            request.Segment = "";
            request.Method = "POST";

            var sb = new StringBuilder();
            sb.AppendLine(GetSenderName());
            sb.Append(message);

            request.Data = new
            {
                text = sb.ToString()
            };

            var response = sender.Send(request);
            return response;
        }

        public bool SendMessage(string message)
        {
            if (string.IsNullOrEmpty(_options.WebhookUrl))
            {
                _logger.LogWarning("No se puede enviar mensaje a Slack: WebhookUrl no configurada");
                return false;
            }

            var intentos = 0;
            Exception ultimoError = null;

            while (intentos < _options.MaxRetries)
            {
                try
                {
                    if (intentos > 0)
                    {
                        _logger.LogInformation($"Reintentando envío a Slack (intento {intentos + 1} de {_options.MaxRetries})");
                        Thread.Sleep(_options.RetryDelayMilliseconds);
                    }

                    var response = SendMessageInternal(message);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (intentos > 0)
                        {
                            _logger.LogInformation($"Mensaje enviado exitosamente a Slack después de {intentos + 1} intentos");
                        }
                        return true;
                    }

                    _logger.LogWarning($"Error al enviar mensaje a Slack. Status: {response.StatusCode}");
                }
                catch (Exception ex)
                {
                    ultimoError = ex;
                    _logger.LogError(ex, $"Error al enviar mensaje a Slack (intento {intentos + 1} de {_options.MaxRetries})");
                }

                intentos++;
            }

            if (ultimoError != null)
            {
                _logger.LogError(ultimoError, $"No se pudo enviar el mensaje a Slack después de {_options.MaxRetries} intentos");
            }

            return false;
        }

        private string GetSenderName()
        {
            var name = System.Reflection.Assembly.GetEntryAssembly().GetName();
            return $"{name.Name} v{name.Version.ToString(3)}";
        }
    }
}
