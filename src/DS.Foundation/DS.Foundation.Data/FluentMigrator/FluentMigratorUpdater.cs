using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using FluentMigrator.Runner;
using FluentMigrator.Runner.Conventions;
using FluentMigrator.Runner.VersionTableInfo;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.FluentMigrator
{
    /// <summary>
    /// FluentMigrator Updater 
    /// Se encarga de la actualización de la estructura de la base de datos, 
    /// se indica mediante constructor un Data Access Point con los datos de conexión.
    ///
    /// v0.5 (2024-05-06)
    /// Se agrega un nombre de tabla de migraciones historicas personalizado.
    /// Se agrega una mejora en la determinación de los assemblies que deben ser escaneados.
    ///
    /// v0.4 (2023-04-13)
    /// Permite seleccionar el esquema (schema) en el cual se van a aplicar las migrations.
    /// 
    /// v0.3 (2023-01-03)
    /// </summary>
    public sealed class FluentMigratorUpdater(DatabaseAccessPointOptions dap)
    {
        private Assembly[]? assemblies = null;
        public void ScanInAllAssemblies()
        {
            var type = typeof(IFluentMigratorRepository);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(s => s.GetTypes())
                                .Where(p => type.IsAssignableFrom(p) && p.IsClass)
                                .Select(x => x.Assembly)
                                .Distinct()
                                .ToArray();

            this.assemblies = assemblies;
        }

        public void ScanInExecutingAssembly()
        {
            this.assemblies = [Assembly.GetExecutingAssembly()];
        }

        public void ScanInCallingAssembly()
        {
            this.assemblies = [Assembly.GetCallingAssembly()];
        }

        public void ScanIn(Assembly assembly)
        {
            this.assemblies = [assembly];
        }

        public void Run()
        {
            var fluentMigrationServiceProvider = CreateFluentMigrationServiceProvider();

            // Put the database update into a scope to ensure
            // that all resources will be disposed.
            using (var scope = fluentMigrationServiceProvider.CreateScope())
            {
                UpdateDatabase(scope.ServiceProvider);
            }
        }

        /// <summary>
        /// Update the database
        /// </sumamry>
        private void UpdateDatabase(IServiceProvider serviceProvider)
        {
            // Instantiate the runner
            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            // Execute the migrations
            runner.MigrateUp();
            //runner.MigrateDown(0);
        }

        /// <summary>
        /// Configure the dependency injection services
        /// </sumamry>
        private IServiceProvider CreateFluentMigrationServiceProvider()
        {

            var services = new ServiceCollection();

            if (!string.IsNullOrEmpty(dap.Schema))
            {
                // Set the default schema where all migrations be applied
                services.AddSingleton<IConventionSet>(new DefaultConventionSet(dap.Schema, null));
            }

            // Add common FluentMigrator services
            services.AddFluentMigratorCore()
            // Configure runner by setting up a builder
            .ConfigureRunner(builder =>
            {
                bool use_engine = false;
#if USE_MYSQL
                if (dap.Engine == DbEngine.MySql)
                {
                    builder = builder.AddMySql8();
                    use_engine = true;
                }
#endif
#if USE_MSSQL
                if (dap.Engine == DbEngine.SqlServer)
                {
                    builder = builder.AddSqlServer();
                    use_engine = true;
                }
#endif
#if USE_PGSQL
                if (dap.Engine == DbEngine.Postgres)
                {
                    builder = builder.AddPostgres();
                    use_engine = true;
                }
#endif
#if USE_SQLITE
                if (dap.Engine == DbEngine.SQLite)
                {
                    builder = builder.AddSQLite();
                    use_engine = true;
                }
#endif
                if (!use_engine)
                {
                    throw new Exception("database engine not supported");
                }

                // Set the connection string
                builder = builder.WithGlobalConnectionString(dap.ConnectionString);
                // Define the assembly containing the migrations
                builder = builder.ScanIn(this.assemblies).For.Migrations();
            })
            //enable custom version table
            .AddScoped(typeof(IVersionTableMetaData), typeof(CustomVersionTableMetaData))
            // Enable logging to console in the FluentMigrator way
            .AddLogging(lb => lb.AddFluentMigratorConsole());
            // Build the service provider
            return services.BuildServiceProvider(false);
        }
    }
}
