using DS.Foundation.Security;
using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Extensions
{
    public static class ResponseContractExtensions
    {
        public static void FillWithAppEvent(this BaseResponseContract res, AppEvent appEvent)
        {
            var um = new UserMessageContract()
            {
                Caption = appEvent.UserMessage.Caption,
                Text = appEvent.UserMessage.Text,
                Code = appEvent.UserMessage.Code,
                Type = appEvent.UserMessage.Type,
            };
            res.Messages.Add(um);
            res.Message = um.Text;
        }
    }
}
