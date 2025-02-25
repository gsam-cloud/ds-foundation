using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UserMessage
{
    public abstract class UserMessageSourceBase : IUserMessageSource
    {
        protected Dictionary<string, IUserMessage> Messages { get; private set; } = new Dictionary<string, IUserMessage>();

        public IUserMessage this[string key] => Get(key);

        protected void Add(IUserMessage msg)
        {
            if (Messages.ContainsKey(msg.Code))
            {
                Messages[msg.Code] = msg;
            }
            else
            {
                Messages.Add(msg.Code, msg);
            }
        }

        public IUserMessage Get(string code)
        {
            return Messages[code];
        }

        public bool ContainsKey(string key)
        {
            return Messages.ContainsKey(key);
        }
    }
}
