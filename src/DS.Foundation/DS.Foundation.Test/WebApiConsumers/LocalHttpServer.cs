using System.Collections.Specialized;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace DS.Foundation.Test.WebApiConsumers
{
    /// <summary>
    /// Minimal HTTP server on localhost for tests; <c>handler</c> receives the request path and headers
    /// and returns the status code and JSON body.
    /// </summary>
    internal sealed class LocalHttpServer : IDisposable
    {
        private readonly HttpListener listener = new HttpListener();
        private readonly Func<string, NameValueCollection, Task<(int Status, string Body)>> handler;

        public LocalHttpServer(Func<string, NameValueCollection, Task<(int Status, string Body)>> handler)
        {
            this.handler = handler;
            BaseUrl = $"http://localhost:{GetFreePort()}/";
            listener.Prefixes.Add(BaseUrl);
            listener.Start();
            _ = Task.Run(AcceptLoop);
        }

        public LocalHttpServer(Func<string, NameValueCollection, (int Status, string Body)> handler)
            : this((path, headers) => Task.FromResult(handler(path, headers)))
        {
        }

        public string BaseUrl { get; }

        private async Task AcceptLoop()
        {
            while (listener.IsListening)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await listener.GetContextAsync();
                }
                catch
                {
                    return;
                }

                _ = Task.Run(async () =>
                {
                    try
                    {
                        var (status, body) = await handler(ctx.Request.Url.AbsolutePath.TrimStart('/'), ctx.Request.Headers);
                        var bytes = Encoding.UTF8.GetBytes(body);
                        ctx.Response.StatusCode = status;
                        ctx.Response.ContentType = "application/json";
                        await ctx.Response.OutputStream.WriteAsync(bytes);
                        ctx.Response.Close();
                    }
                    catch
                    {
                    }
                });
            }
        }

        private static int GetFreePort()
        {
            var tcp = new TcpListener(IPAddress.Loopback, 0);
            tcp.Start();
            var port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            tcp.Stop();
            return port;
        }

        public void Dispose()
        {
            listener.Close();
        }
    }

    internal sealed class ManualTimeProvider : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new DateTimeOffset(2026, 10, 19, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
