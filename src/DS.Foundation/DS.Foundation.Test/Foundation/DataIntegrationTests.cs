using DS.Foundation.Configuration.Options.DataIntegration;
using DS.Foundation.DataIntegration;
using DS.Foundation.Services.DataIntegration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text;

namespace DS.Foundation.Test.FoundationTests
{
    public class DataIntegrationTests
    {
        private sealed class RecordingStep : DataStepService
        {
            private readonly List<string> _log;

            public RecordingStep(List<string> log) : base(NullLogger.Instance) => _log = log;

            public override void Execute()
            {
                base.Execute();
                _log.Add(options.Type + ":" + context.Parameters["run"]);
            }
        }

        private sealed class TestTask : DataTaskService
        {
            public TestTask(List<string> log) : base(NullLogger.Instance)
            {
                extractor = new RecordingStep(log);
                transformer = new RecordingStep(log);
                loader = new RecordingStep(log);
            }
        }

        private sealed class TestLane : DataLaneService
        {
            public TestLane() : base(NullLogger.Instance)
            {
            }

            public DataLaneContext Context => context;
        }

        private static DataFile CreateDataFile(string content = "a,b\n1,2") =>
            new DataFile("data.csv", "text/csv", new MemoryStream(Encoding.UTF8.GetBytes(content)));

        private static async Task<WebApplication> StartEchoServerAsync()
        {
            var builder = WebApplication.CreateSlimBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            var app = builder.Build();
            app.MapPost("/upload", async (HttpRequest request) =>
            {
                var form = await request.ReadFormAsync();
                var file = form.Files.Single();
                using var reader = new StreamReader(file.OpenReadStream());
                var content = await reader.ReadToEndAsync();
                return $"{file.Name}|{file.FileName}|{file.ContentType}|{content}|{request.Headers.UserAgent}";
            });
            await app.StartAsync();
            return app;
        }

        private static string UploadUrl(WebApplication app) =>
            app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.Single() + "/upload";

        [Fact]
        public void DataFile_WithoutStream_HasNoContent()
        {
            var file = new DataFile("report.final.pdf", "application/pdf");

            Assert.Equal("report", file.Name);
            Assert.Equal("report.final.pdf", file.FileName);
            Assert.Equal("application/pdf", file.ContentType);
            Assert.Equal(0, file.ContentLength);
            Assert.Null(file.DataStream);
        }

        [Fact]
        public void DataFile_CopiesTheStreamAndReadsItsContent()
        {
            var source = new MemoryStream(Encoding.UTF8.GetBytes("a,b\n1,2"));
            source.Seek(0, SeekOrigin.End);

            var file = new DataFile("data.csv", "text/csv", source);
            using var copy = new MemoryStream();
            file.CopyTo(copy);

            Assert.Equal("data", file.Name);
            Assert.Equal(7, file.ContentLength);
            Assert.Equal("a,b\n1,2", file.Content);
            Assert.Equal("a,b\n1,2", file.Content);
            Assert.Equal(0, copy.Position);
            Assert.Equal("a,b\n1,2", Encoding.UTF8.GetString(copy.ToArray()));
        }

        [Fact]
        public void DataFile_SetDataStream_ReplacesTheContent()
        {
            var file = CreateDataFile("old");
            Assert.Equal("old", file.Content);

            file.SetDataStream(new MemoryStream(Encoding.UTF8.GetBytes("new content")));

            Assert.Equal(11, file.ContentLength);
            Assert.Equal("new content", file.Content);
        }

        [Fact]
        public void DataFileHttpUploader_SaveToTemp_WritesTheFile()
        {
            var file = new DataFile($"{Guid.NewGuid():N}.csv", "text/csv", new MemoryStream(Encoding.UTF8.GetBytes("x;y")));

            var path = new DataFileHttpUploader().SaveToTemp(file);
            try
            {
                Assert.Equal(Path.Combine(Path.GetTempPath(), file.FileName), path);
                Assert.Equal("x;y", File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public async Task DataFileHttpUploader_Send_PostsTheFileAsMultipart()
        {
            await using var app = await StartEchoServerAsync();

            var response = await Task.Run(() => new DataFileHttpUploader("TestAgent").Send(CreateDataFile(), UploadUrl(app)));

            Assert.Equal("data|data.csv|text/csv|a,b\n1,2|TestAgent", response);
        }

        [Fact]
        public async Task DataFileHttpUploader_Send_WithoutUserAgent_PostsTheFile()
        {
            await using var app = await StartEchoServerAsync();

            var response = await Task.Run(() => new DataFileHttpUploader("").Send(CreateDataFile(), UploadUrl(app)));

            Assert.Equal("data|data.csv|text/csv|a,b\n1,2|", response);
        }

        [Fact]
        public async Task DataFileHttpUploader_UploadMultipartRaw_PostsTheFile()
        {
            await using var app = await StartEchoServerAsync();

            var response = await Task.Run(() => new DataFileHttpUploader().UploadMultipartRaw(
                Encoding.UTF8.GetBytes("raw"), "file", "raw.txt", "text/plain", UploadUrl(app)));

            Assert.Equal("file|raw.txt|text/plain|raw|HttpUploader", response);
        }

        [Fact]
        public void DataFileHttpUploader_Send_ReturnsEmptyWhenTheRequestFails()
        {
            Assert.Equal("", new DataFileHttpUploader().Send(CreateDataFile(), "http://127.0.0.1:1/upload"));
        }

        [Fact]
        public void DataTaskService_RunsExtractTransformAndLoadInOrder()
        {
            var log = new List<string>();
            var task = new TestTask(log);
            var context = new DataLaneContext { WorkingDirectory = "existing", Parameters = { ["run"] = "1" } };
            var options = new DataTaskOptions
            {
                Steps =
                {
                    new DataStepOptions { Type = "L" },
                    new DataStepOptions { Type = "E" },
                    new DataStepOptions { Type = "T" },
                },
            };

            task.Setup(context, options);
            task.Execute();

            Assert.Equal("existing", context.WorkingDirectory);
            Assert.Equal(new[] { "E:1", "T:1", "L:1" }, log);
        }

        [Fact]
        public void DataTaskAndLaneServices_CreateAWorkingDirectoryWhenMissing()
        {
            var taskContext = new DataLaneContext();
            var laneContext = new DataLaneContext();
            var lane = new TestLane();

            new TestTask(new List<string>()).Setup(taskContext, new DataTaskOptions());
            lane.Setup(laneContext);
            lane.Execute();
            try
            {
                Assert.True(Directory.Exists(taskContext.WorkingDirectory));
                Assert.True(Directory.Exists(laneContext.WorkingDirectory));
                Assert.NotEqual(taskContext.WorkingDirectory, laneContext.WorkingDirectory);
                Assert.Same(laneContext, lane.Context);
            }
            finally
            {
                Directory.Delete(taskContext.WorkingDirectory);
                Directory.Delete(laneContext.WorkingDirectory);
            }
        }

        [Fact]
        public void DataLaneService_KeepsAnExistingWorkingDirectory()
        {
            var context = new DataLaneContext { WorkingDirectory = "existing" };

            new TestLane().Setup(context);

            Assert.Equal("existing", context.WorkingDirectory);
        }

        [Fact]
        public void DataLaneContext_StartsEmpty()
        {
            var context = new DataLaneContext();

            Assert.Empty(context.Parameters);
            Assert.Empty(context.BagContainer);
            Assert.Empty(context.Messages);
            Assert.False(context.WithSqlDataRetention);
            Assert.Equal("", context.WorkingDirectory);
        }
    }
}
