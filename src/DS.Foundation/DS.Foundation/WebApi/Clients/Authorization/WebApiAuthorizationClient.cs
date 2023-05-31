using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients.Authorization
{
    public abstract class WebApiAuthorizationClient<TData> : WebApiIntegrator<TData>
    {
        public WebApiAuthorizationClient(WebApiIntegratorContext context) : base(context)
        {
        }
    }
}
