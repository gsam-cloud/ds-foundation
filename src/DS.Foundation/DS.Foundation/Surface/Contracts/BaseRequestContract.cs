using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Surface.Contracts
{
    public class BaseRequestContract
    {
        public String? MachineIdentifier { get; set; }
        public String? MachineActivator { get; set; }
        public String? MachineName { get; set; }
        public String? MachineCurrentDateTimeInTicks { get; set; }
        public String? UserSessionID { get; set; }
    }
}
