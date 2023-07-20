using DS.Foundation.Configuration.Options;
using Microsoft.Extensions.DependencyInjection;
using NHibernate.Cfg;
using NHibernate.Dialect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.NHibernate
{
    public static class NHibernateExtensions
    {
        /// <summary>
        /// Se encarga de configurar NHibernate y permitir su utilización mediante IoC
        /// </summary>
        /// <param name="services"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        /// <see cref="https://gunnarpeipman.com/aspnet-core-nhibernate/"/>
        public static IServiceCollection AddNHibernate(this IServiceCollection services, DatabaseAccessPointOptions dap)
        {
            var configuration = new global::NHibernate.Cfg.Configuration();

            configuration.DataBaseIntegration(c =>
            {
                if (dap.Engine == DS.Foundation.Configuration.DbEngine.SqlServer)
                {
                    c.Dialect<MsSql2008Dialect>();
                    c.ConnectionString = dap.ConnectionString;
                    c.KeywordsAutoImport = Hbm2DDLKeyWords.AutoQuote;
                    //c.SchemaAction = SchemaAutoAction.Validate;
                    //c.LogFormattedSql = true;
                    //c.LogSqlInConsole = true;
                }
                else if (dap.Engine == Foundation.Configuration.DbEngine.Postgres)
                {
                    c.Dialect<PostgreSQLDialect>();
                    c.ConnectionString = dap.ConnectionString;
                    c.KeywordsAutoImport = Hbm2DDLKeyWords.AutoQuote;
                    //c.SchemaAction = SchemaAutoAction.Validate;
                    c.LogFormattedSql = true;
                    c.LogSqlInConsole = true;
                }
            });


            configuration.AddAssembly(typeof(NHibernateExtensions).Assembly);

            var sessionFactory = configuration.BuildSessionFactory();
            services.AddSingleton(sessionFactory);

            services.AddScoped(factory => sessionFactory.OpenSession());
            services.AddScoped<SessionWrapper>();

            return services;
        }
    }
}
