using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.ErrorManagement
{
    public interface IErrorMessageSource
    {
        bool ContainsKey(string key);
        IErrorMessage this[string key] { get; }
    }
}
