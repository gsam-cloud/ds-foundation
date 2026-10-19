using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using FluentMigrator.Runner;
using FluentMigrator.Runner.Conventions;
using FluentMigrator.Runner.Initialization;
using FluentMigrator.Runner.VersionTableInfo;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reflection;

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
    public sealed class FluentMigratorUpdater
    {
        private Assembly[] assemblies = null;

        DatabaseAccessPointOptions dap;
        public FluentMigratorUpdater(DatabaseAccessPointOptions dap)
        {
            this.dap = dap;
        }
        public FluentMigratorUpdater ScanInAllAssemblies()
        {
            var type = typeof(IFluentMigratorRepository);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                                .SelectMany(s => s.GetTypes())
                                .Where(p => type.IsAssignableFrom(p) && p.IsClass)
                                .Select(x => x.Assembly)
                                .Distinct()
                                .ToArray();

            this.assemblies = assemblies;
            return this;
        }

        [Obsolete("Scans DS.Foundation.Data instead of the application's assembly, so it never finds its migrations. Use ScanIn(typeof(AnyMigration).Assembly) instead.")]
        public FluentMigratorUpdater ScanInExecutingAssembly()
        {
            this.assemblies = new Assembly[] { Assembly.GetExecutingAssembly() };
            return this;
        }

        public FluentMigratorUpdater ScanInCallingAssembly()
        {
            this.assemblies = new Assembly[] { Assembly.GetCallingAssembly() };
            return this;
        }

        public FluentMigratorUpdater ScanIn(Assembly assembly)
        {
            this.assemblies = new Assembly[] { assembly };
            return this;
        }

        Type versionTableMetadataType = typeof(CustomVersionTableMetaData);
        public FluentMigratorUpdater SetVersionTableMetaDataType(Type type)
        {
            this.versionTableMetadataType = type;
            return this;
        }

        /// <summary>
        /// Ejecuta las migrations pendientes de aplicacion en la base de datos.
        /// </summary>
        /// <param name="tag">cuando se indica, se ejecutan unicamente las migrations que tienen el tag especificado</param>
        public void Run(string tag = "")
        {
            var fluentMigrationServiceProvider = CreateFluentMigrationServiceProvider(tag);

            // Put the database update into a scope to ensure
            // that all resources will be disposed.
            using (var scope = fluentMigrationServiceProvider.CreateScope())
            {
                UpdateDatabase(scope.ServiceProvider);
            }
        }

        /// <summary>
        /// Update the database
        /// </summary>
        private void UpdateDatabase(IServiceProvider serviceProvider)
        {
            // Instantiate the runner
            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            // Execute the migrations
            runner.MigrateUp();
            //runner.MigrateDown(0); //TODO: implement database downgrade if needed
        }

        /// <summary>
        /// Configure the dependency injection services
        /// </summary>
        private IServiceProvider CreateFluentMigrationServiceProvider(string tag)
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
                if (dap.Engine == DbEngine.MySQL)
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
                if (dap.Engine == DbEngine.PostgreSQL)
                {
                    builder = builder.AddPostgres();
                    use_engine = true;
                }
#endif
#if USE_MARIA
                if (dap.Engine == DbEngine.MariaDB)
                {
                    builder = builder.AddMySql8();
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
            .Configure<RunnerOptions>(opt =>
            {
                if (!string.IsNullOrEmpty(tag))
                {
                    opt.Tags = new[] { tag };
                }
            })
            //enable custom version table
            .AddScoped(typeof(IVersionTableMetaData), versionTableMetadataType)
            // Enable logging to console in the FluentMigrator way
            .AddLogging(lb => lb.AddFluentMigratorConsole());
            // Build the service provider
            return services.BuildServiceProvider(false);
        }
    }
}
