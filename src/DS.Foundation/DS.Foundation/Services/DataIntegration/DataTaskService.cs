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
    public class DataTaskService
    {
        protected ILogger logger;
        protected DataLaneContext context;
        protected DataTaskOptions options;
        protected DataStepService extractor;
        public DataTaskService(ILogger logger)
        {
            this.logger = logger;
            this.context = null!;
            this.options = null!;
            this.extractor = null!;
        }

        public virtual void Setup(DataLaneContext context, DataTaskOptions options)
        {
            this.context = context;
            this.options = options;
        }

        protected virtual void Extract()
        {
            var options = this.options.Steps.Single(x => x.Type == "E");
            extractor.Setup(context, options);
            extractor.Execute();
        }
        protected virtual void Transform()
        {

        }
        protected virtual void Load()
        {

        }

        public virtual void Execute()
        {
            this.Extract();
            this.Transform();
            this.Load();
        }
    }
}
