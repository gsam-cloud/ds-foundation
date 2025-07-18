using DS.Foundation.Configuration.Options.DataIntegration;
using DS.Foundation.DataIntegration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Services.DataIntegration
{
    public abstract class DataLaneService
    {
        protected ILogger logger;
        protected DataLaneContext context;
        public DataLaneService(ILogger logger)
        {
            this.logger = logger;
            this.context = null!;
        }

        public virtual void Setup(DataLaneContext context)
        {
            this.context = context;
            if (string.IsNullOrEmpty(this.context.WorkingDirectory))
            {
                var prefix = Guid.NewGuid().ToString("N");
                this.context.WorkingDirectory = System.IO.Directory.CreateTempSubdirectory(prefix).FullName;
            }
        }

        public virtual void Execute()
        {

        }
    }
}
