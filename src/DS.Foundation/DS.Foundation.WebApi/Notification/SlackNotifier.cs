using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Notification
{
    public class SlackNotifier : ISystemNotifier, IApplicationService
    {
        private static readonly HttpClient sharedClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };

        private readonly SlackOptions _options;
        private readonly ILogger<SlackNotifier> _logger;

        public SlackNotifier(
            IOptionsSnapshot<SlackOptions> options,
            ILogger<SlackNotifier> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        /// <summary>
        /// Sends <paramref name="message"/> to the Slack webhook, retrying up to <see cref="SlackOptions.MaxRetries"/> times.
        /// Blocks the calling thread; prefer <see cref="SendMessageAsync"/>.
        /// </summary>
        /// <returns><c>true</c> when Slack answers 200 OK; <c>false</c> when the webhook is not configured or every attempt fails.</returns>
        [Obsolete("Use SendMessageAsync.")]
        public bool SendMessage(string message)
        {
            return SendMessageAsync(message, CancellationToken.None).ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Sends <paramref name="message"/> to the Slack webhook, retrying up to <see cref="SlackOptions.MaxRetries"/> times.
        /// Each attempt is limited to <see cref="SlackOptions.TimeoutSeconds"/>. Never throws for delivery errors; they are logged.
        /// </summary>
        /// <returns><c>true</c> when Slack answers 200 OK; <c>false</c> when the webhook is not configured or every attempt fails.</returns>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
        public async Task<bool> SendMessageAsync(string message, CancellationToken cancellationToken = default)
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
                        await Task.Delay(_options.RetryDelayMilliseconds, cancellationToken).ConfigureAwait(false);
                    }

                    using (var response = await SendMessageInternalAsync(message, cancellationToken).ConfigureAwait(false))
                    {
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
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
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

        private async Task<HttpResponseMessage> SendMessageInternalAsync(string message, CancellationToken cancellationToken)
        {
            var sb = new StringBuilder();
            sb.AppendLine(GetSenderName());
            sb.Append(message);

            var body = JsonSerializer.Serialize(new { text = sb.ToString() });

            using (var request = new HttpRequestMessage(HttpMethod.Post, _options.WebhookUrl))
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));
                return await sharedClient.SendAsync(request, timeout.Token).ConfigureAwait(false);
            }
        }

        private string GetSenderName()
        {
            var name = System.Reflection.Assembly.GetEntryAssembly()?.GetName();
            return name == null ? "" : $"{name.Name} v{name.Version?.ToString(3)}";
        }
    }
}
