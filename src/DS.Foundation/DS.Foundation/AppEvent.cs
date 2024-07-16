using DS.Foundation.UserMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation
{
    public class AppEvent
    {
        public string Username { get; set; }
        public IUserMessage UserMessage { get; set; }
        public string ExceptionMessage { get; set; } = "";


        public string GetTemplateMessage()
        {
            return "{Username}{UserMessageCode}{UserMessageText}{ExceptionMessage}";

        }
        public object[] ToParams()
        {
            return new object[] { this.Username, this.UserMessage.Code, this.UserMessage.Text, ExceptionMessage };
        }

    }
}
