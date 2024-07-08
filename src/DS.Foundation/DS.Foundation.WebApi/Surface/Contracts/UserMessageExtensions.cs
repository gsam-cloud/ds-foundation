using DS.Foundation.UserMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DS.Foundation.WebApi.Surface.Contracts
{
    public static class UserMessageExtensions
    {
        public static UserMessageContract ToUserMessage(this IUserMessage userMessage)
        {
            return new UserMessageContract()
            {
                Caption = userMessage.Caption,
                Code = userMessage.Code,
                Text = userMessage.Text,
                Type = userMessage.Type
            };
        }
    }
}
