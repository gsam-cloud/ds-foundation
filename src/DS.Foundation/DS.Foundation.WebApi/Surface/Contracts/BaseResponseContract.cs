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
        public required string Message { get; set; }
        public List<ErrorContract> Errors { get; private set; } = new List<ErrorContract>();

        public void LoadFromEventError(ErrorEvent ee)
        {
            this.Success = false;
            this.Message = ee.error_message;

            this.Errors.Add(new ErrorContract()
            {
                Code = ee.error_code,
                Description = ee.error_message,
                ExceptionMessage = ee.exception_message,
            });
        }

    }
}
