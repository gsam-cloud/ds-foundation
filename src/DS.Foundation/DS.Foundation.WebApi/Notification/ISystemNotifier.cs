using System;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Notification
{
    public interface ISystemNotifier
    {
        [Obsolete("Use SendMessageAsync.")]
        bool SendMessage(string message);

        Task<bool> SendMessageAsync(string message, CancellationToken cancellationToken = default);
    }
}
