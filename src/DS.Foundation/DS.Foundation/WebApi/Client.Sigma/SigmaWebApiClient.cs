using DS.Foundation.WebApi.Surface.Contracts;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Sigma
{
    public class SigmaWebApiClient<TData> : WebApiClient<List<TData>>
    {
        
        public SigmaWebApiClient(WebApiClientContext context) : base(context)
        {
            this.authorizer = new SigmaWebApiAuthorizer(context);
        }

        public virtual List<TData> Search(SearchContract search)
        {
            return InternalExecute("");
        }
    }
}
