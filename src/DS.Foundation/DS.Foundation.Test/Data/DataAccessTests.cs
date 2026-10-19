using System.Data.Common;
using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DataIntegration;
using DS.Foundation.Data.Database;
using DS.Foundation.Data.ORM;

namespace DS.Foundation.Test.Data
{
    public class DataAccessTests
    {
        private static DataStoreOptions Store(string password = "p")
        {
            return new DataStoreOptions
            {
                Type = DataStoreTypeEnum.Database,
                Host = "host",
                Port = 1234,
                Path = "db",
                Security = new DataSecurityOptions { Username = "u", Password = password }
            };
        }

        [Theory]
        [InlineData(DbEngine.MySQL, "Server=host;Port=1234;Database=db;User ID=u;Password=p")]
        [InlineData(DbEngine.MariaDB, "Server=host;Port=1234;Database=db;User ID=u;Password=p")]
        [InlineData(DbEngine.SqlServer, "Server=host,1234;Database=db;User ID=u;Password=p;TrustServerCertificate=True")]
        [InlineData(DbEngine.PostgreSQL, "Host=host;Port=1234;Database=db;Username=u;Password=p")]
        [InlineData(DbEngine.Oracle, "Data Source=host:1234/db;User ID=u;Password=p")]
        [InlineData(DbEngine.SQLite, "Data Source=db")]
        public void DatabaseAccessPointFactory_BuildsTheConnectionStringForEachEngine(DbEngine engine, string expected)
        {
            var dap = new DatabaseAccessPointFactory(engine).CreateFrom(Store());

            Assert.Equal(engine, dap.Engine);
            Assert.Equal(expected, dap.ConnectionString);
        }

        [Theory]
        [InlineData("a;b=c\"d")]
        [InlineData("x'y; Database=other")]
        public void DatabaseAccessPointFactory_PreservesPasswordsWithSeparators(string password)
        {
            var dap = new DatabaseAccessPointFactory(DbEngine.SqlServer).CreateFrom(Store(password));

            var parsed = new DbConnectionStringBuilder { ConnectionString = dap.ConnectionString };
            Assert.Equal(password, parsed["Password"]);
            Assert.Equal("db", parsed["Database"]);
        }

        [Fact]
        public void DatabaseAccessPointFactory_TrustServerCertificateCanBeDisabled()
        {
            var factory = new DatabaseAccessPointFactory(DbEngine.SqlServer) { TrustServerCertificate = false };

            var dap = factory.CreateFrom(Store());

            Assert.EndsWith("TrustServerCertificate=False", dap.ConnectionString);
        }

        [Fact]
        public void DatabaseAccessPointFactory_ReturnsNullForNonDatabaseStores()
        {
            var store = Store();
            store.Type = DataStoreTypeEnum.FileSystem;

            Assert.Null(new DatabaseAccessPointFactory().CreateFrom(store));
        }

        [Fact]
        public void AbstractDbManager_ParsesQuotedValuesWithCaseInsensitiveKeys()
        {
            var dap = new DatabaseAccessPointOptions { ConnectionString = "Server=host;Database=db;Password='a;b=c\"d'" };

            var manager = new InspectableDbManager(dap);

            Assert.Equal("a;b=c\"d", manager.Parameters["Password"]);
            Assert.Equal("db", manager.Parameters["DATABASE"]);
            Assert.Equal(3, manager.Parameters.Count);
        }

        [Fact]
        public void NHibernateEntity_HashCodeDoesNotChangeWhenTheIdIsAssigned()
        {
            var entity = new GuidEntity();
            var set = new HashSet<GuidEntity> { entity };

            entity.Id = Guid.NewGuid();

            Assert.Contains(entity, set);
        }

        [Fact]
        public void NHibernateEntity_WithNullReferenceId_IsTransient()
        {
            var a = new StringEntity();
            var b = new StringEntity();

            Assert.NotEqual(a, b);
            Assert.Equal(a, a);
            a.GetHashCode();
        }

        [Fact]
        public void NHibernateEntity_PersistentEntitiesWithTheSameIdAreEqual()
        {
            var a = new StringEntity { Id = "1" };
            var b = new StringEntity { Id = "1" };

            Assert.True(a == b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void AgnosticEntity_WithNullId_ComparesWithoutThrowing()
        {
            var a = new AgnosticStringEntity();
            var b = new AgnosticStringEntity();

            Assert.True(a == b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.False(a == new AgnosticStringEntity { Id = "1" });
        }

        private sealed class AgnosticStringEntity : AgnosticEntity<string>
        {
        }

        private sealed class InspectableDbManager : AbstractDbManager
        {
            public InspectableDbManager(DatabaseAccessPointOptions dap) : base(dap)
            {
            }

            public Dictionary<string, string> Parameters => connectionParameters;
        }

        private sealed class GuidEntity : NHibernateEntity<Guid>
        {
        }

        private sealed class StringEntity : NHibernateEntity<string>
        {
        }
    }
}
