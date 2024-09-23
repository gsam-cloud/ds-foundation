using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    public class ErrorContract
    {
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public string ExceptionMessage { get; set; } = "";
    }
}
