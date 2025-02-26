using DS.Foundation.UserMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security
{
    public class AppEvent
    {
        public string Username { get; set; } = null!;
        public IUserMessage UserMessage { get; set; } = null!;
        public string ExceptionMessage { get; set; } = "";


        public string GetTemplateMessage()
        {
            return "{Username}{UserMessageCode}{UserMessageText}{ExceptionMessage}";

        }
        public object[] ToParams()
        {
            return new object[] { Username, UserMessage.Code, UserMessage.Text, ExceptionMessage };
        }

        public void Fill(IUserMessage userMessage)
        {
            userMessage.Code = UserMessage.Code;
            userMessage.Caption = UserMessage.Caption;
            userMessage.Text = UserMessage.Text;
            if (!string.IsNullOrEmpty(ExceptionMessage))
            {
                userMessage.Text += ExceptionMessage;
            }
        }
    }
}
