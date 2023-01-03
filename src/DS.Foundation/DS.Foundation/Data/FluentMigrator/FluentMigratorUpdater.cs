using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using FluentMigrator.Runner;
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
    /// Se encarga de la actualización de la estructura de la base de datos
    /// 
    /// FluentMigrator Updater v0.3 (2023-01-03)
    /// </summary>
    public class FluentMigratorUpdater
    {
        private readonly DatabaseAccessPointOptions dap;
        private readonly Assembly[] assemblies;

        public FluentMigratorUpdater(
            DatabaseAccessPointOptions dap)
        {
            this.dap = dap;

            var type = typeof(IFluentMigratorRepository);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(s => s.GetTypes())
                                .Where(p => type.IsAssignableFrom(p) && p.IsClass)
                                .Select(x => x.Assembly)
                                .Distinct()
                                .ToArray();

            this.assemblies = assemblies;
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
            return new ServiceCollection()
                // Add common FluentMigrator services
                .AddFluentMigratorCore()
                // Configure runner by setting up a builder
                .ConfigureRunner(builder =>
                {

                    if (dap.Engine == DbEngine.SqlServer)
                    {
                        builder = builder.AddSqlServer();
                    }
                    else if (dap.Engine == DbEngine.Postgres)
                    {
                        builder = builder.AddPostgres();
                    }
                    else if (dap.Engine == DbEngine.SQLite)
                    {
                        builder = builder.AddSQLite();
                    }

                    // Set the connection string
                    builder = builder.WithGlobalConnectionString(dap.ConnectionString);
                    // Define the assembly containing the migrations
                    builder = builder.ScanIn(this.assemblies).For.Migrations();
                })
                // Enable logging to console in the FluentMigrator way
                .AddLogging(lb => lb.AddFluentMigratorConsole())
                // Build the service provider
                .BuildServiceProvider(false);
        }
    }
}
