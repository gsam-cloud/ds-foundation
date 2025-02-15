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
    public abstract class DataStepService
    {
        protected ILogger logger;
        protected DataLaneContext context;
        protected DataStepOptions options;
        public DataStepService(ILogger logger)
        {
            this.logger = logger;
            this.context = null!;
            this.options = null!;
        }

        public virtual void Setup(DataLaneContext context, DataStepOptions options)
        {
            this.context = context;
            this.options = options;
        }

        public virtual void Execute()
        {

        }
    }
}
