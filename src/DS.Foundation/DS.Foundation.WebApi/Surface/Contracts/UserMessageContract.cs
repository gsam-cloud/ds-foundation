using DS.Foundation.UserMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    public class UserMessageContract : IUserMessage
    {
        public string Code { get; set; } = "";
        public string Type { get; set; } = "";
        public string Caption { get; set; } = "";
        public string Text { get; set; } = "";
    }
}
