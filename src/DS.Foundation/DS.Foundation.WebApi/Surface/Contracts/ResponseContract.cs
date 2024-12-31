using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    public class ResponseContract<T> : BaseResponseContract
    {
        public T Data { get; set; } = default!;
    }
}
