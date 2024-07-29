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

        public void Fill(IUserMessage userMessage)
        {
            //this.Success = false;

            //userMessage = this.UserMessage . UserMessage.ToUserMessage();
            userMessage.Code = this.UserMessage.Code;
            userMessage.Caption = this.UserMessage.Caption;
            userMessage.Text = this.UserMessage.Text;
            if (!string.IsNullOrEmpty(this.ExceptionMessage))
            {
                userMessage.Text += this.ExceptionMessage;
            }

        }

    }
}
