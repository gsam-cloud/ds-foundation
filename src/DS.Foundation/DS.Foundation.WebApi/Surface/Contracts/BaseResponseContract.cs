using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    public class BaseResponseContract
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<UserMessageContract> Messages { get; private set; } = new List<UserMessageContract>();

        public void LoadFromAppEvent(AppEvent appEvent)
        {
            this.Success = false;

            var userMessage = appEvent.UserMessage.ToUserMessage();
            if (!string.IsNullOrEmpty(appEvent.ExceptionMessage))
            {
                userMessage.Text += appEvent.ExceptionMessage;
            }

            this.Message = userMessage.Text;
            this.Messages.Add(userMessage);
        }

    }
}
