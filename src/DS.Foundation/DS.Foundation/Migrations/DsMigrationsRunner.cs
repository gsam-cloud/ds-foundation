using DS.Foundation.Configuration.Options.Migrations;
using DS.Foundation.Configuration.Options.WebApi;
using DS.Foundation.Extensions;
using DS.Foundation.WebApi.Consumer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Migrations
{
    public class DsMigrationsRunner : IFoundationService
    {
        IConfiguration configuration;
        public DsMigrationsRunner(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public void Run()
        {
            //call database migration microservice
            var mig = configuration.GetSection("Migrations").Get<MigrationsOptions>();
            if (mig != null)
            {
                if (mig.WebApi != null)
                {
                    if (!string.IsNullOrEmpty(mig.WebApi.BaseUrl))
                    {
                        var ctx = new WebApiConsumerContext();
                        ctx.ApiName = "migrations";
                        ctx.BaseUrl = mig.WebApi.BaseUrl;
                        var caller = new WebApiConsumer(ctx);
                        var status = caller.Execute("apply", "POST");

                        if (status == System.Net.HttpStatusCode.OK)
                        {
                            return;
                        }
                    }
                }
            }

            var msg = "No fue posible aplicar las migrations.";
            Console.WriteLine(msg);
            throw new Exception(msg);

        }
    }
}
