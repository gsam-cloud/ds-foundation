using DS.Foundation.WebApi.Surface.Contracts;
using RestSharp;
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

        public virtual List<TData> Search(string segment, SearchContract search)
        {
            var response = this.Execute(segment, RestSharp.Method.POST, search);
            return response.Data;
        }

        public virtual TData Get(string endpoint, SearchContract search)
        {
            var response = this.Execute(endpoint, RestSharp.Method.POST, search);
            return response.Data.First();
        }
    }
}
