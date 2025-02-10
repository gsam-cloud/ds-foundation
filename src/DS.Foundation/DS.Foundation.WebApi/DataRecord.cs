using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi
{
    public class DataRecord
    {
        public string Key { get; set; } = "";
        public string Type { get; set; } = "";
        public string GenericType { get; set; } = "";
        public object Value { get; set; } = "";
    }
}
