using DS.Foundation.DataIntegration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace DS.Foundation.Services.DataIntegration
{
    public abstract class DataLaneService
    {
        protected ILogger logger;
        protected DataLaneContext context;
        public DataLaneService(ILogger logger)
        {
            this.logger = logger;
            this.context = null;
        }

        public virtual void Setup(DataLaneContext context)
        {
            this.context = context;
            if (string.IsNullOrEmpty(this.context.WorkingDirectory))
            {
                var temp = System.IO.Path.GetTempPath();
                Directory.CreateDirectory(temp);
                var prefix = Guid.NewGuid().ToString("N");
                this.context.WorkingDirectory = System.IO.Directory.CreateDirectory(System.IO.Path.Combine(temp, prefix)).FullName;
            }
        }

        public virtual void Execute()
        {

        }
    }
}
