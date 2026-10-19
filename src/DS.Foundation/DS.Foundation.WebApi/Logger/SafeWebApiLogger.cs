using DS.Foundation.WebApi.Logging;
using System;

namespace DS.Foundation.WebApi.Logger
{
    /// <summary>
    /// Logging is best effort: a failing <see cref="IWebApiLogger"/> must not fail the request being logged.
    /// </summary>
    internal static class SafeWebApiLogger
    {
        internal static void TryInformation(this IWebApiLogger logger, WebApiLogEvent evento)
        {
            try
            {
                logger?.Information(evento);
            }
            catch
            {
            }
        }

        internal static void TryError(this IWebApiLogger logger, WebApiLogEvent evento, Exception exception)
        {
            try
            {
                logger?.Error(evento, exception);
            }
            catch
            {
            }
        }
    }
}
