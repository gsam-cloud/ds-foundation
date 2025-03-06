using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options.DataIntegration
{
    public class DataLaneOptions
    {
        public Guid InstanceGuid { get; set; } = Guid.NewGuid();

        public string Type { get; set; } = "";
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int Order { get; set; }
        public bool Enabled { get; set; }
        public string TenantCode { get; set; } = "";
        public List<DataTaskOptions> Tasks { get; set; } = new List<DataTaskOptions>();
    }
}
