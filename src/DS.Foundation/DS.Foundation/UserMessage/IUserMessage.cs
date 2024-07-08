using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UserMessage
{
    public interface IUserMessage
    {
        string Code { get; }
        string Type { get; }
        string Caption { get; }
        string Text { get; }
    }
}
