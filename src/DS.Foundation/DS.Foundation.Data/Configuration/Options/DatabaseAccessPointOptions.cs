using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options
{
    public sealed class DatabaseAccessPointOptions
    {
        public DbEngine Engine { get; set; }
        public string Version { get; set; } = "";
        public string ConnectionString { get; set; } = "";
        public string Schema { get; set; } = "";
    }
}
