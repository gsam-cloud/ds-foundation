using DS.Foundation.UserMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security
{
    public class AppEventFactory
    {
        UserMessageRepository _userMessageRepository;
        public AppEventFactory(UserMessageRepository _userMessageRepository)
        {
            this._userMessageRepository = _userMessageRepository;
        }
        public AppEvent Create(string username, string user_message_code)
        {
            var appEvent = new AppEvent()
            {
                Username = username,
                UserMessage = _userMessageRepository.Get(user_message_code)
            };
            return appEvent;
        }

        public AppEvent Create(string username, string user_message_code, Exception exception)
        {
            var appEvent = new AppEvent()
            {
                Username = username,
                UserMessage = _userMessageRepository.Get(user_message_code)
            };
            appEvent.ExceptionMessage = GetExceptionMessage(exception);
            return appEvent;
        }

        private string GetExceptionMessage(Exception ex)
        {
            var sb = new StringBuilder();
            sb.Append(ex.Message);

            if (ex.InnerException != null)
            {
                ex = ex.InnerException;
                sb.Append(" / ");
                sb.Append(ex.Message);
            }

            return sb.ToString();
        }
    }
}
