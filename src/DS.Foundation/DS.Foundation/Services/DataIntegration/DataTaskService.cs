using DS.Foundation.Configuration.Options.DataIntegration;
using DS.Foundation.DataIntegration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Services.DataIntegration
{
    public abstract class DataTaskService
    {
        protected ILogger logger;
        protected DataLaneContext context;
        protected DataTaskOptions options;
        protected DataStepService extractor;
        protected DataStepService transformer;
        protected DataStepService loader;
        public DataTaskService(ILogger logger)
        {
            this.logger = logger;
            this.context = null;
            this.options = null;
            this.extractor = null;
            this.transformer = null;
            this.loader = null;
        }

        public virtual void Setup(DataLaneContext context, DataTaskOptions options)
        {
            this.context = context;
            if (string.IsNullOrEmpty(this.context.WorkingDirectory))
            {
                var temp = System.IO.Path.GetTempPath();
                Directory.CreateDirectory(temp);
                var prefix = Guid.NewGuid().ToString("N");
                this.context.WorkingDirectory = System.IO.Directory.CreateDirectory(System.IO.Path.Combine(temp, prefix)).FullName;
            }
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
            var options = this.options.Steps.Single(x => x.Type == "T");
            transformer.Setup(context, options);
            transformer.Execute();
        }
        protected virtual void Load()
        {
            var options = this.options.Steps.Single(x => x.Type == "L");
            loader.Setup(context, options);
            loader.Execute();
        }

        public virtual void Execute()
        {
            this.Extract();
            this.Transform();
            this.Load();
        }
    }
}
