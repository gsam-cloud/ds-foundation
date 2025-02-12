using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataLaneContext
    {
        public Dictionary<string, ICollection> BagContainer { get; set; } = new Dictionary<string, ICollection>();
        public bool WithSqlDataRetention { get; set; }
        public string WorkingDirectory { get; set; } = "";
    }
}
