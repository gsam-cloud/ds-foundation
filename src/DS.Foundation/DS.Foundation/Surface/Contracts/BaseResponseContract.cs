using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Surface.Contracts
{
    public class BaseResponseContract
    {
        public Boolean Success { get; set; }
        public String? ErrorCode { get; set; }
        public String? ErrorDescription { get; set; }
        public String? ExceptionMessage { get; set; }
    }
}
