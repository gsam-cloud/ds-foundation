using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DataIntegration;
using System.Data.Common;

namespace DS.Foundation.Data.Database
{
    public class DatabaseAccessPointFactory
    {
        DbEngine engine;
        public DatabaseAccessPointFactory(DbEngine engine = DbEngine.PostgreSQL)
        {
            this.engine = engine;
        }
        public DatabaseAccessPointOptions CreateFrom(DataStoreOptions options)
        {
            if (options.Type != DataStoreTypeEnum.Database) return null;

            var dap = new DatabaseAccessPointOptions();
            dap.Engine = this.engine;
            dap.ConnectionString = GetConnectionStringFor(options);
            dap.Schema = GetSchemaFor(options);

            return dap;
        }

        /// <summary>
        /// Whether SQL Server connection strings accept the server certificate without validating it.
        /// Defaults to <c>true</c> for compatibility; set it to <c>false</c> in production when the server has a trusted certificate.
        /// </summary>
        public bool TrustServerCertificate { get; set; } = true;

        private string GetConnectionStringFor(DataStoreOptions options)
        {
            var builder = new DbConnectionStringBuilder();

            if (engine == DbEngine.SqlServer)
            {
                builder["Server"] = $"{options.Host},{options.Port}";
                builder["Database"] = options.Path;
                builder["User ID"] = options.Security.Username;
                builder["Password"] = options.Security.Password;
                builder["TrustServerCertificate"] = TrustServerCertificate ? "True" : "False";
            }
            else if (engine == DbEngine.PostgreSQL)
            {
                builder["Host"] = options.Host;
                builder["Port"] = options.Port;
                builder["Database"] = options.Path;
                builder["Username"] = options.Security.Username;
                builder["Password"] = options.Security.Password;
            }
            else
            {
                throw new System.ArgumentOutOfRangeException(nameof(engine), engine, "Only SqlServer and PostgreSQL are supported.");
            }

            return builder.ConnectionString;
        }

        private string GetSchemaFor(DataStoreOptions options)
        {
            if (engine == DbEngine.SqlServer)
            {
                return "dbo";
            }
            else if (engine == DbEngine.PostgreSQL)
            {
                return "public";
            }
            return "";
        }
    }
}