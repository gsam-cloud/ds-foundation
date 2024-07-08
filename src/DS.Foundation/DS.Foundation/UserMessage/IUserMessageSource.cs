using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UserMessage
{
    public interface IUserMessageSource
    {
        bool ContainsKey(string key);
        IUserMessage this[string key] { get; }
    }
}
