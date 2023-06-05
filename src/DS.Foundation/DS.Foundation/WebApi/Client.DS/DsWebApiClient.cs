using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.DS
{
    public class DsWebApiClient<TData> : WebApiClient<ResponseContract<List<TData>>>
    {
        public DsWebApiClient(WebApiClientContext context) : base(context)
        {
        }

        public virtual ResponseContract<List<TData>> Search(SearchContract search)
        {
            return this.InternalSearch("");
        }
    }
}
