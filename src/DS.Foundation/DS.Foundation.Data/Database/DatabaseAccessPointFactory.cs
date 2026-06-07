using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DataIntegration;

namespace DS.Foundation.Data.Database
{
    public class DatabaseAccessPointFactory
    {
        DbEngine engine;
        public DatabaseAccessPointFactory(DbEngine engine = DbEngine.MySQL)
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

        private string GetConnectionStringFor(DataStoreOptions options)
        {
            if (engine == DbEngine.MySQL)
            {
                return $"Server={options.Host};" +
                    $"Port={options.Port};" +
                    $"Database={options.Path};" +
                    $"User ID={options.Security.Username};" +
                    $"Password={options.Security.Password}";
            }
            else if (engine == DbEngine.SqlServer)
            {
                return $"Server={options.Host},{options.Port};" +
                    $"Database={options.Path};" +
                    $"User ID={options.Security.Username};" +
                    $"Password={options.Security.Password};" +
                    $"TrustServerCertificate=True;";
            }
            else if (engine == DbEngine.PostgreSQL)
            {
                return $"Host={options.Host};" +
                    $"Port={options.Port};" +
                    $"Database={options.Path};" +
                    $"Username={options.Security.Username};" +
                    $"Password={options.Security.Password}";
            }
            else if (engine == DbEngine.Oracle)
            {
                return $"Data Source={options.Host}:{options.Port}/{options.Path};" +
                    $"User ID={options.Security.Username};" +
                    $"Password={options.Security.Password}";
            }
            else if (engine == DbEngine.SQLite)
            {
                return $"Data Source={options.Path};";
            }
            else if (engine == DbEngine.MariaDB)
            {
                return $"Server={options.Host};" +
                    $"Port={options.Port};" +
                    $"Database={options.Path};" +
                    $"User ID={options.Security.Username};" +
                    $"Password={options.Security.Password}";
            }

            return "";
        }

        private string GetSchemaFor(DataStoreOptions options)
        {
            if (engine == DbEngine.MySQL)
            {
                return "";
            }
            else if (engine == DbEngine.SqlServer)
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
