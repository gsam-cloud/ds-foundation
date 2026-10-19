using DS.Foundation.BusinessLogic;
using DS.Foundation.Ensambladores;
using DS.Foundation.Extensibilidad;
using DS.Foundation.Extensibilidad.Componentes;
using DS.Foundation.Security;
using DS.Foundation.UserMessage;
using Microsoft.Extensions.Logging.Abstractions;

namespace DS.Foundation.Test.FoundationTests
{
    public class DomainModelTests
    {
        private sealed class Message : IUserMessage
        {
            public string Code { get; set; }
            public string Type { get; set; }
            public string Caption { get; set; }
            public string Text { get; set; }
        }

        private sealed class MessageSource : UserMessageSourceBase
        {
            public MessageSource(params IUserMessage[] messages)
            {
                foreach (var message in messages)
                {
                    Add(message);
                }
            }
        }

        private sealed class TestContenedor : Contenedor
        {
        }

        private sealed class TestComponente : Componente
        {
            public TestComponente()
            {
            }

            public TestComponente(Contenedor contenedor) : base(contenedor)
            {
            }

            public Contenedor Contenedor => contenedor;

            public override IEnumerable<Componente> GetItems() => Enumerable.Empty<Componente>();
        }

        private sealed class TestSistema : Sistema
        {
            public TestSistema(Contenedor contenedor) : base(contenedor)
            {
            }

            public override IEnumerable<Componente> GetItems() => Enumerable.Empty<Componente>();
        }

        private sealed class TestSubsistema : Subsistema
        {
            public TestSubsistema(Contenedor contenedor) : base(contenedor)
            {
            }
        }

        private sealed class TestModulo : Modulo
        {
            public TestModulo(Contenedor contenedor) : base(contenedor)
            {
            }
        }

        private sealed class TestSubmodulo : Submodulo
        {
            public TestSubmodulo(Contenedor contenedor) : base(contenedor)
            {
            }

            public override IEnumerable<Componente> GetItems() => Enumerable.Empty<Componente>();
        }

        private sealed class TestContract : DinamoDataContract
        {
        }

        private sealed class TestBusinessLogicManager : BusinessLogicManager
        {
            public TestBusinessLogicManager() : base(NullLogger.Instance)
            {
            }

            public IReadOnlyDictionary<string, string> Parameters => paramRegistry;
        }

        [Fact]
        public void UserMessageRepository_ReturnsTheMessageFromTheFirstSourceThatHasIt()
        {
            var repository = new UserMessageRepository();
            repository.AddSource(new MessageSource(new Message { Code = "A", Text = "first" }));
            repository.AddSource(new MessageSource(new Message { Code = "A", Text = "second" }, new Message { Code = "B", Text = "b" }));

            Assert.Equal("first", repository.Get("A").Text);
            Assert.Equal("b", repository.Get("B").Text);
            Assert.Throws<KeyNotFoundException>(() => repository.Get("C"));
        }

        [Fact]
        public void UserMessageSourceBase_ReplacesMessagesWithTheSameCode()
        {
            var source = new MessageSource(new Message { Code = "A", Text = "old" }, new Message { Code = "A", Text = "new" });

            Assert.True(source.ContainsKey("A"));
            Assert.False(source.ContainsKey("B"));
            Assert.Equal("new", source["A"].Text);
            Assert.Equal("new", source.Get("A").Text);
        }

        [Fact]
        public void AppEventFactory_CreatesEventsWithTheMessageAndExceptionText()
        {
            var repository = new UserMessageRepository();
            repository.AddSource(new MessageSource(new Message { Code = "E1", Caption = "Error", Text = "Falló." }));
            var factory = new AppEventFactory(repository);

            var simple = factory.Create("jdoe", "E1");
            var withException = factory.Create("jdoe", "E1", new InvalidOperationException("outer", new Exception("inner")));
            var withoutInner = factory.Create("jdoe", "E1", new Exception("only"));

            Assert.Equal("jdoe", simple.Username);
            Assert.Equal("", simple.ExceptionMessage);
            Assert.Equal("outer / inner", withException.ExceptionMessage);
            Assert.Equal("only", withoutInner.ExceptionMessage);
        }

        [Fact]
        public void AppEvent_ExposesTemplateParametersAndFillsMessages()
        {
            var appEvent = new AppEvent
            {
                Username = "jdoe",
                UserMessage = new Message { Code = "E1", Caption = "Error", Text = "Falló." },
                ExceptionMessage = " Detalle",
            };
            var filled = new Message();
            var filledWithoutException = new Message();

            appEvent.Fill(filled);
            appEvent.ExceptionMessage = "";
            appEvent.Fill(filledWithoutException);

            Assert.Equal("{Username}{UserMessageCode}{UserMessageText}{ExceptionMessage}", appEvent.GetTemplateMessage());
            Assert.Equal(new object[] { "jdoe", "E1", "Falló.", "" }, appEvent.ToParams());
            Assert.Equal("E1", filled.Code);
            Assert.Equal("Error", filled.Caption);
            Assert.Equal("Falló. Detalle", filled.Text);
            Assert.Equal("Falló.", filledWithoutException.Text);
        }

        [Fact]
        public void ArbolDeDesensamblado_TracksObjectsByReference()
        {
            var tree = new ArbolDeDesensamblado();
            var entity = new object();

            Assert.False(tree.FueDesensamblado(entity));
            Assert.True(tree.FueDesensamblado(entity));
            tree.DesmarcarDesensamblado(entity);
            tree.MarcarDesensamblado(entity);
            Assert.True(tree.FueDesensamblado(entity));
            Assert.False(tree.FueDesensamblado(new object()));
        }

        [Fact]
        public void ComparadorDeItemsDesensamblados_ComparesByReference()
        {
            var comparer = new ComparadorDeItemsDesensamblados();
            IEqualityComparer<object> equality = comparer;
            var first = new object();
            var second = new object();

            Assert.Equal(0, comparer.Compare(first, first));
            Assert.True(comparer.Compare(first, second) < 0);
            Assert.True(equality.Equals(first, first));
            Assert.False(equality.Equals(first, second));
            Assert.Equal(equality.GetHashCode(first), equality.GetHashCode(first));
        }

        [Fact]
        public void DinamoDataContract_InitializesTimestampAndFlags()
        {
            var before = DateTime.UtcNow.Ticks;

            var contract = new TestContract { Id = Guid.NewGuid() };

            Assert.InRange(contract.TimeStamp, before, DateTime.UtcNow.Ticks);
            Assert.False(contract.EsSoloId);
            Assert.NotEqual(Guid.Empty, contract.Id);
        }

        [Fact]
        public void IgnorarTemporalmenteSiFueDesensamblado_IsNotImplemented()
        {
            Assert.Throws<NotImplementedException>(() => new IgnorarTemporalmenteSiFueDesensamblado(new object()));
        }

        [Fact]
        public void Componentes_UseTheGivenOrDefaultContainerAndExposeTheirItems()
        {
            var contenedor = new TestContenedor();
            contenedor.DisplayFormOfType(typeof(string));
            var previousDefault = Contenedor.Default;
            Contenedor.Default = contenedor;
            try
            {
                var componente = new TestComponente
                {
                    Id = Guid.NewGuid(),
                    Code = 1,
                    FunctionCode = 2,
                    Name = "Name",
                    Description = "Description",
                    Icon = "icon",
                    Image = new MemoryStream(),
                    EntryUrl = "/entry",
                };

                Assert.Same(contenedor, componente.Contenedor);
                Assert.Equal(1, componente.Code);
                Assert.Equal(2, componente.FunctionCode);
                Assert.Equal("Name", componente.Name);
                Assert.Equal("Description", componente.Description);
                Assert.Equal("icon", componente.Icon);
                Assert.NotNull(componente.Image);
                Assert.Equal("/entry", componente.EntryUrl);
                Assert.NotEqual(Guid.Empty, componente.Id);
                Assert.Empty(componente.GetItems());
            }
            finally
            {
                Contenedor.Default = previousDefault;
            }

            var other = new TestContenedor();
            var modulo = new TestModulo(other);
            modulo.Items.Add(new TestSubmodulo(other));
            var subsistema = new TestSubsistema(other);
            subsistema.Items.Add(modulo);

            Assert.Same(other, new TestComponente(other).Contenedor);
            Assert.Single(modulo.GetItems());
            Assert.Same(modulo, Assert.Single(subsistema.GetItems()));
            Assert.Empty(new TestSistema(other).GetItems());
            Assert.Empty(new TestSubmodulo(other).GetItems());
        }

        [Fact]
        public void BusinessLogicManager_LoadsParameters()
        {
            var manager = new TestBusinessLogicManager();

            manager.LoadParameters(new List<KeyValuePair<string, string>> { new("a", "1"), new("b", "2") });

            Assert.Equal("1", manager.Parameters["a"]);
            Assert.Equal("2", manager.Parameters["b"]);
            Assert.Throws<ArgumentException>(() => manager.LoadParameters(new List<KeyValuePair<string, string>> { new("a", "1"), new("a", "2") }));
        }
    }
}
