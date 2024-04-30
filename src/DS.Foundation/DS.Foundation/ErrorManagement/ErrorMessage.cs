using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.ErrorManagement
{
    public class ErrorMessage : IErrorMessage
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }
}
