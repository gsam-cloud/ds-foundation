using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options.DataIntegration
{
    public class DataStoreOptions
    {
        public DataStoreTypeEnum Type { get; set; }
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string Path { get; set; } = "";
        public bool IsPathDirectory { get; set; }
        public string Filter { get; set; } = "";

        [Obsolete("Utilizar DataSecurityOptions en reemplazo")]
        public string Username { get; set; } = "";

        [Obsolete("Utilizar DataSecurityOptions en reemplazo")]
        public string Password { get; set; } = "";
        public DataSecurityOptions Security { get; set; } = new DataSecurityOptions();
    }

    public enum DataStoreTypeEnum
    {

        Database,
        FileSystem,
        SecureFtp,
        RestApi,
        SoapWebService,
        DataLaneContext
    }
}
