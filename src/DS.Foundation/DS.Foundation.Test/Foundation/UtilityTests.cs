using DS.Foundation.Collections.Generics;
using DS.Foundation.DateTimeManipulation;
using DS.Foundation.Threading;
using System.Runtime.InteropServices;

namespace DS.Foundation.Test.FoundationTests
{
    public class UtilityTests
    {
        public sealed class SingleInstance : Singleton<SingleInstance>
        {
            public SingleInstance()
            {
            }

            public SingleInstance(SingleInstance other) : base(other)
            {
            }
        }

        [Fact]
        public void StringCodeConverter_Base64_RoundTrips()
        {
            Assert.Equal("SG9sYSDDsQ==", StringCodeConverter.ToBase64("Hola ñ"));
            Assert.Equal("Hola ñ", StringCodeConverter.FromBase64("SG9sYSDDsQ=="));
        }

        [Fact]
        public void StringCodeConverter_Hexadecimal_RoundTrips()
        {
            var longText = "Un texto de más de dieciséis bytes";

            Assert.Equal("486F6C61", StringCodeConverter.ToHexadecimal("Hola"));
            Assert.Equal("Hola", StringCodeConverter.FromHexadecimal("486F6C61"));
            Assert.Equal(longText, StringCodeConverter.FromHexadecimal(StringCodeConverter.ToHexadecimal(longText)));
            Assert.Equal(new byte[] { 0x48, 0x6F }, StringCodeConverter.FromHex("48-6F"));
        }

        [Fact]
        public void StringCodeConverter_ToGuid_UsesTheTextBytesPaddedWithZeros()
        {
            Assert.Equal(Guid.Parse("61626300-0000-0000-0000-000000000000"), StringCodeConverter.ToGuid("abc"));
            Assert.Equal(StringCodeConverter.ToGuid("0123456789abcdefXYZ"), StringCodeConverter.ToGuid("0123456789abcdefOTHER"));
        }

        [Fact]
        public void DsConvert_ToGuid_StoresTheIntegerInTheFirstBytes()
        {
            Assert.Equal(Guid.Parse("00000001-0000-0000-0000-000000000000"), DsConvert.ToGuid(1));
            Assert.Equal(Guid.Empty, DsConvert.ToGuid(0));
        }

        [Fact]
        public void HashCodeGenerator_IsDeterministicAndOrderSensitive()
        {
            Assert.Equal(HashCodeGenerator.Get(1, "a", null), HashCodeGenerator.Get(1, "a", null));
            Assert.NotEqual(HashCodeGenerator.Get(1, 2), HashCodeGenerator.Get(2, 1));
            Assert.Equal(1315423911, HashCodeGenerator.Get());
        }

        [Fact]
        public void Singleton_ReturnsTheSameInstance()
        {
            var instance = SingleInstance.Instancia;

            Assert.Same(instance, SingleInstance.Instancia);
            Assert.NotSame(instance, new SingleInstance(instance));
        }

        [Fact]
        public void RunCmd_ExecutesTheProgramAndCapturesItsOutput()
        {
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            var fileName = isWindows ? Environment.GetEnvironmentVariable("ComSpec") : "/bin/sh";
            var arguments = isWindows ? new[] { "/c", "echo", "hello" } : new[] { "-c", "\"echo hello\"" };

            using var command = new RunCmd(fileName, arguments);
            var exitCode = command.Execute();

            Assert.Equal(0, exitCode);
            Assert.Equal("hello", command.GetOutput().Trim());
            Assert.Equal(fileName, command.GetFileName());
            Assert.Equal(string.Join(" ", arguments), command.GetArguments());
        }

        [Fact]
        public void RunCmd_DoesNotHangOnLargeErrorOutputAndReturnsTheExitCode()
        {
            var largeFile = Path.Combine(Path.GetTempPath(), $"ds-foundation-runcmd-{Guid.NewGuid():N}.txt");
            File.WriteAllText(largeFile, new string('x', 1024 * 1024));
            try
            {
                var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
                var fileName = isWindows ? Environment.GetEnvironmentVariable("ComSpec") : "/bin/sh";
                var arguments = isWindows
                    ? new[] { "/c", $"type \"{largeFile}\" 1>&2 & echo done & exit /b 3" }
                    : new[] { "-c", $"\"cat '{largeFile}' 1>&2; echo done; exit 3\"" };

                using var command = new RunCmd(fileName, arguments);
                var execution = Task.Run(command.Execute);

                Assert.True(execution.Wait(TimeSpan.FromSeconds(30)), "RunCmd.Execute did not finish.");
                Assert.Equal(3, execution.Result);
                Assert.Equal("done", command.GetOutput().Trim());
            }
            finally
            {
                File.Delete(largeFile);
            }
        }

        [Fact]
        public void RunCmd_BeforeExecute_HasNoOutput()
        {
            using var command = new RunCmd("program");

            Assert.Null(command.GetOutput());
            Assert.Equal("", command.GetArguments());
        }

        [Fact]
        public void DateTimeRange_GetDateTimeRangeFrom_CoversWholeDays()
        {
            var range = DateTimeRange.GetDateTimeRangeFrom(new DateTime(2026, 10, 19, 15, 30, 0), 2);

            Assert.Equal(new DateTime(2026, 10, 19), range.StartDate);
            Assert.Equal(new DateTime(2026, 10, 21, 23, 59, 59), range.EndDate);
        }

        [Fact]
        public void DateTimeRange_GetDateTimeRange_UsesTheDaysBetweenDates()
        {
            var range = DateTimeRange.GetDateTimeRange(new DateTime(2026, 10, 19, 8, 0, 0), new DateTime(2026, 10, 22, 9, 0, 0));

            Assert.Equal(new DateTime(2026, 10, 19), range.StartDate);
            Assert.Equal(new DateTime(2026, 10, 22, 23, 59, 59), range.EndDate);
        }

        [Fact]
        public void DateTimeRange_GetDateTimeRange_IgnoresTheTimeOfDay()
        {
            var range = DateTimeRange.GetDateTimeRange(new DateTime(2026, 10, 19, 23, 0, 0), new DateTime(2026, 10, 20, 1, 0, 0));

            Assert.Equal(new DateTime(2026, 10, 19), range.StartDate);
            Assert.Equal(new DateTime(2026, 10, 20, 23, 59, 59), range.EndDate);
        }

        [Fact]
        public void DateTimeRange_CurrentPeriods_ContainTheCurrentDate()
        {
            var now = DateTime.Now;
            var today = DateTimeRange.GetTodayDateTimeRange();
            var week = DateTimeRange.GetThisWeekDateTimeRange();
            var month = DateTimeRange.GetThisMonthDateTimeRange();

            Assert.Equal(now.Date, today.StartDate);
            Assert.Equal(now.Date.AddDays(1).AddSeconds(-1), today.EndDate);
            Assert.InRange(now.Date, week.StartDate, week.EndDate);
            Assert.Equal(DayOfWeek.Monday, week.StartDate.DayOfWeek);
            Assert.Equal(TimeSpan.Zero, week.StartDate.TimeOfDay);
            Assert.Equal(DayOfWeek.Sunday, week.EndDate.DayOfWeek);
            Assert.Equal(TimeSpan.FromDays(7).Subtract(TimeSpan.FromSeconds(1)), week.EndDate - week.StartDate);
            Assert.Equal(new DateTime(now.Year, now.Month, 1), month.StartDate);
            Assert.Equal(month.StartDate.AddMonths(1).AddSeconds(-1), month.EndDate);
        }

        [Fact]
        public void SmartQueue_DequeuesUpToTheRequestedSize()
        {
            var queue = new SmartQueue<int>(new[] { 1, 2, 3 });

            Assert.Equal(new[] { 1, 2 }, queue.Dequeue(2));
            Assert.Equal(new[] { 3 }, queue.Dequeue(5));
            Assert.Empty(queue.Dequeue(1));
            Assert.Empty(new SmartQueue<int>());
            Assert.Empty(new SmartQueue<int>(10));
        }

        [Fact]
        public void BufferProductorConsumidor_KeepsOneSlotFree()
        {
            var buffer = new BufferProductorConsumidor<int>(5, 1);

            Assert.True(buffer.Poner(1));
            Assert.True(buffer.Poner(2));
            Assert.True(buffer.Poner(3));
            Assert.True(buffer.Poner(4));
            Assert.False(buffer.Poner(5));
            Assert.Equal(4, buffer.Distancia);
        }

        [Fact]
        public void BufferProductorConsumidor_Sacar_ReturnsBatchesOfTheConfiguredSizeInOrder()
        {
            var buffer = new BufferProductorConsumidor<int>(10, 2);
            for (var i = 1; i <= 5; i++)
            {
                buffer.Poner(i);
            }

            Assert.Equal(new[] { 1, 2 }, buffer.Sacar());
            Assert.Equal(new[] { 3, 4 }, buffer.Sacar());
            Assert.Equal(1, buffer.Distancia);
            Assert.Empty(buffer.Sacar());
            Assert.Equal(1, buffer.Distancia);
        }

        [Fact]
        public void BufferProductorConsumidor_WithConcurrentProducersAndConsumer_DeliversEveryItemOnce()
        {
            const int producers = 4;
            const int itemsPerProducer = 20000;
            var buffer = new BufferProductorConsumidor<int>(64, 8);
            var received = new List<int>();

            var producerTasks = Enumerable.Range(0, producers).Select(producer => Task.Run(() =>
            {
                for (var i = 0; i < itemsPerProducer; i++)
                {
                    var item = producer * itemsPerProducer + i + 1;
                    while (!buffer.Poner(item))
                    {
                        Thread.Yield();
                    }
                }
            })).ToArray();

            var consumer = Task.Run(() =>
            {
                while (received.Count < producers * itemsPerProducer)
                {
                    var batch = buffer.Sacar();
                    if (batch.Length == 0)
                    {
                        batch = Task.WaitAll(producerTasks, 0) ? buffer.SacarTodos() : batch;
                        Thread.Yield();
                    }
                    received.AddRange(batch);
                }
            });

            Assert.True(consumer.Wait(TimeSpan.FromSeconds(60)), "The consumer did not receive every item.");
            Assert.DoesNotContain(0, received);
            Assert.Equal(producers * itemsPerProducer, received.Distinct().Count());
            Assert.Equal(0, buffer.Distancia);
        }

        [Fact]
        public void BufferProductorConsumidor_SacarTodos_EmptiesTheBuffer()
        {
            var buffer = new BufferProductorConsumidor<string>(10, 5);
            buffer.Poner("a");
            buffer.Poner("b");

            Assert.Empty(buffer.Sacar());
            Assert.Equal(new[] { "a", "b" }, buffer.SacarTodos());
            Assert.Empty(buffer.SacarTodos());
            Assert.Equal(0, buffer.Distancia);
        }
    }
}
