using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client
{
    public class DsWebApiClient<TData> : WebApiIntegrator<ResponseContract<List<TData>>>
    {
        public DsWebApiClient(WebApiIntegratorContext context) : base(context)
        {
        }

        public virtual ResponseContract<List<TData>> Search(SearchContract search)
        {
            return this.InternalExecute();
        }
    }
}
