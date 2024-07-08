using DS.Foundation.ErrorManagement;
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

        public void LoadFromEventError(ErrorEvent ee)
        {
            this.Success = false;
            this.Message = ee.error_message;

            this.Messages.Add(new UserMessageContract()
            {
                Type = "ERROR",
                Caption = "Error",
                Code = ee.error_code,
                Text = ee.error_message + "|" + ee.exception_message,
            });
        }

    }
}
