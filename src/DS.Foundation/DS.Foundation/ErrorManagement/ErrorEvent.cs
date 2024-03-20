using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.ErrorManagement
{
    public class ErrorEvent
    {
        public string usuario;
        public string error_code;
        public string error_message;
        public string exception_message;

        public ErrorEvent(string usuario)
        {
            this.usuario = usuario;
        }

        public ErrorEvent(string usuario, string error_code)
        {
            this.usuario = usuario;
            this.error_code = error_code;
            this.error_message = ErrorMessageRepository.Get(error_code).Description;
        }

        public ErrorEvent(string usuario, string error_code, Exception exception)
        {
            this.usuario = usuario;
            this.error_code = error_code;
            this.error_message = ErrorMessageRepository.Get(error_code).Description;
            this.exception_message = this.GetExceptionMessage(exception);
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

        public string GetTemplateMessage()
        {
            return "{User}{ErrorCode}{ErrorMessage}{ExceptionMessage}";

        }
        public object[] ToParams()
        {
            return new object[] { this.usuario, this.error_code, this.error_message, this.exception_message };
        }
    }
}
