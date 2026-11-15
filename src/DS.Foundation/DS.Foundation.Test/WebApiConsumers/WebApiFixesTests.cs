using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.Diagnostics;
using DS.Foundation.WebApi.Authorizer;
using DS.Foundation.WebApi.Client;
using DS.Foundation.WebApi.Consumer;
using DS.Foundation.WebApi.Logger;
using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Notification;
using DS.Foundation.WebApi.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DS.Foundation.Test.WebApiConsumers
{
    public class WebApiFixesTests
    {
        private static Func<string, NameValueCollection, (int, string)> TokenServer(ConcurrentQueue<string> authorizationHeaders, Func<int, string> tokenResponse)
        {
            var tokenCalls = 0;
            return (path, headers) =>
            {
                if (path == "token")
                {
                    return (200, tokenResponse(Interlocked.Increment(ref tokenCalls)));
                }

                authorizationHeaders.Enqueue(headers["Authorization"] ?? "");
                return (200, "{}");
            };
        }

        private static WebApiConsumerContext ConsumerContext(string baseUrl, ManualTimeProvider clock)
        {
            var ctx = new WebApiConsumerContext { BaseUrl = baseUrl, TimeProvider = clock };
            ctx.BagContainer["Authentication"] = new WebApiAuthentication { Username = "u", Password = "p" };
            return ctx;
        }

        [Fact]
        public void WebApiConsumer_RenewsTheOAuth2TokenBeforeItExpires()
        {
            var headers = new ConcurrentQueue<string>();
            using var server = new LocalHttpServer(TokenServer(headers, n => $"{{\"access_token\":\"t{n}\",\"expires_in\":60}}"));
            var clock = new ManualTimeProvider();
            var ctx = ConsumerContext(server.BaseUrl, clock);
            ctx.Authorizer = new WebApiOAuth2Authorizer(new WebApiConsumerContext { BaseUrl = server.BaseUrl, TimeProvider = clock }, "token", "id", "secret");
            var consumer = new WebApiConsumer(ctx);

            consumer.Send(new WebApiRequest("data"));
            clock.Now = clock.Now.AddSeconds(20);
            consumer.Send(new WebApiRequest("data"));
            clock.Now = clock.Now.AddSeconds(20);
            consumer.Send(new WebApiRequest("data"));

            Assert.Equal(new[] { "Bearer t1", "Bearer t1", "Bearer t2" }, headers.ToArray());
            Assert.Equal(clock.Now.AddSeconds(60), ((WebApiAuthorization)ctx.BagContainer["Authorization"]).ExpiresAt);
        }

        [Fact]
        public void WebApiConsumer_DoesNotKeepAnEmptyTokenAfterAFailedLogin()
        {
            var headers = new ConcurrentQueue<string>();
            using var server = new LocalHttpServer(TokenServer(headers, n => n == 1
                ? "{\"error\":\"invalid_grant\"}"
                : "{\"access_token\":\"ok\"}"));
            var clock = new ManualTimeProvider();
            var ctx = ConsumerContext(server.BaseUrl, clock);
            ctx.Authorizer = new WebApiOAuth2Authorizer(new WebApiConsumerContext { BaseUrl = server.BaseUrl }, "token", "id", "secret");
            var consumer = new WebApiConsumer(ctx);

            consumer.Send(new WebApiRequest("data"));
            consumer.Send(new WebApiRequest("data"));
            consumer.Send(new WebApiRequest("data"));

            Assert.Equal(new[] { "", "Bearer ok", "Bearer ok" }, headers.ToArray());
        }

        [Fact]
        public void WebApiConsumer_AuthorizerSharingTheContext_DoesNotRecurse()
        {
            var headers = new ConcurrentQueue<string>();
            using var server = new LocalHttpServer(TokenServer(headers, n => $"{{\"access_token\":\"t{n}\"}}"));
            var ctx = ConsumerContext(server.BaseUrl, new ManualTimeProvider());
            ctx.Authorizer = new WebApiOAuth2Authorizer(ctx, "token", "id", "secret");

            new WebApiConsumer(ctx).Send(new WebApiRequest("data"));

            Assert.Equal(new[] { "Bearer t1" }, headers.ToArray());
        }

        [Fact]
        public void WebApiClient_RenewsAnExpiredAuthorization()
        {
            var headers = new ConcurrentQueue<string>();
            using var server = new LocalHttpServer(TokenServer(headers, n => $"{{\"access_token\":\"t{n}\",\"expires_in\":60}}"));
            var clock = new ManualTimeProvider();
            var ctx = new WebApiClientContext { BaseUrl = server.BaseUrl, TimeProvider = clock };
            ctx.Authentication = new WebApiAuthentication { Username = "u", Password = "p" };
            ctx.Authorizer = new WebApiOAuth2Authorizer(new WebApiConsumerContext { BaseUrl = server.BaseUrl, TimeProvider = clock }, "token", "id", "secret");
            var client = new WebApiClient<Dictionary<string, object>>(ctx);

            client.Execute("data", "GET");
            client.Execute("data", "GET");
            clock.Now = clock.Now.AddMinutes(1);
            client.Execute("data", "GET");

            Assert.Equal(new[] { "Bearer t1", "Bearer t1", "Bearer t2" }, headers.ToArray());
        }

        [Fact]
        public void WebApiClient_KeepsEveryResponseWhenTwoArriveInTheSameTick()
        {
            using var server = new LocalHttpServer((path, headers) => (200, "{}"));
            var ctx = new WebApiClientContext { BaseUrl = server.BaseUrl, TimeProvider = new ManualTimeProvider() };
            var client = new WebApiClient<Dictionary<string, object>>(ctx);

            Assert.NotNull(client.Execute("data", "GET"));
            Assert.NotNull(client.Execute("data", "GET"));

            Assert.Equal(2, ctx.BagContainer.Keys.Count(k => k.EndsWith("|data")));
        }

        [Fact]
        public void WebApiConsumer_AFailingLoggerDoesNotFailTheRequest()
        {
            using var server = new LocalHttpServer((path, headers) => (200, "{}"));
            var ctx = new WebApiConsumerContext { BaseUrl = server.BaseUrl, Logger = new ThrowingLogger() };

            var response = new WebApiConsumer(ctx).Send(new WebApiRequest("data"));

            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public void WebApiClientContext_Clone_CopiesTheBagAndContinuesTheRecordNumbering()
        {
            using var server = new LocalHttpServer((path, headers) => (200, "{}"));
            var original = new WebApiClientContext { BaseUrl = server.BaseUrl, KeepSendRecords = true };
            new WebApiConsumer(original).Send(new WebApiRequest("data"));

            var clone = original.Clone();
            clone.KeepSendRecords = true;
            new WebApiConsumer(clone).Send(new WebApiRequest("data"));

            Assert.Equal(new[] { "SR-1" }, original.BagContainer.Keys.ToArray());
            Assert.Equal(new[] { "SR-1", "SR-2" }, clone.BagContainer.Keys.ToArray());
        }

        [Fact]
        public void MemoryWebApiLogger_AcceptsConcurrentEvents()
        {
            var logger = new MemoryWebApiLogger();

            Parallel.For(0, 10000, i =>
            {
                if (i % 2 == 0) logger.Information(new WebApiLogEvent());
                else logger.Error(new WebApiLogEvent(), new Exception());
            });
        }

        [Fact]
        public async Task SlackNotifier_RetriesAndReturnsFalseWhenSlackFails()
        {
            var calls = 0;
            using var server = new LocalHttpServer((path, headers) =>
            {
                Interlocked.Increment(ref calls);
                return (500, "{}");
            });
            var notifier = Notifier(new SlackOptions { WebhookUrl = server.BaseUrl, MaxRetries = 3, RetryDelayMilliseconds = 1 });

            Assert.False(await notifier.SendMessageAsync("hola"));
            Assert.Equal(3, calls);
        }

        [Fact]
        public async Task SlackNotifier_LimitsEachAttemptToTimeoutSeconds()
        {
            using var server = new LocalHttpServer(async (path, headers) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(30));
                return (200, "{}");
            });
            var notifier = Notifier(new SlackOptions { WebhookUrl = server.BaseUrl, MaxRetries = 2, RetryDelayMilliseconds = 1, TimeoutSeconds = 1 });

            var watch = Stopwatch.StartNew();
            Assert.False(await notifier.SendMessageAsync("hola"));

            Assert.True(watch.Elapsed < TimeSpan.FromSeconds(10), $"took {watch.Elapsed}");
        }

        [Fact]
        public void SlackNotifier_SendMessage_SucceedsOn200()
        {
            using var server = new LocalHttpServer((path, headers) => (200, "ok"));

            Assert.True(Notifier(new SlackOptions { WebhookUrl = server.BaseUrl }).SendMessage("hola"));
        }

        private static SlackNotifier Notifier(SlackOptions options)
        {
            return new SlackNotifier(new Snapshot(options), NullLogger<SlackNotifier>.Instance);
        }

        private sealed class Snapshot : IOptionsSnapshot<SlackOptions>
        {
            public Snapshot(SlackOptions value) => Value = value;
            public SlackOptions Value { get; }
            public SlackOptions Get(string name) => Value;
        }

        private sealed class ThrowingLogger : IWebApiLogger
        {
            public void Information(WebApiLogEvent evento) => throw new IOException("disk full");
            public void Error(WebApiLogEvent evento, Exception exception) => throw new IOException("disk full");
        }
    }
}
