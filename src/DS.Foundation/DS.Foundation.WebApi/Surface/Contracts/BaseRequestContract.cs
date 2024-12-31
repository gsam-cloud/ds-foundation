using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    public class BaseRequestContract
    {
        public string MachineIdentifier { get; set; } = "";
        public string MachineActivator { get; set; } = "";
        public string MachineName { get; set; } = "";
        public string MachineCurrentDateTimeInTicks { get; set; } = "";
        public string UserSessionID { get; set; } = "";
    }
}
