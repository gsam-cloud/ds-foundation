using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client
{
    internal class Tester
    {
        public void Test1()
        {
            var ctx = new WebApiClientContext();
            var client = new WebApiClient<ProductoSearchResponseDto>(ctx);
            var response = client.Execute("/api/module/search", "POST");
            var productos = response.Data;
        }
    }

    public class ProductoSearchResponseDto : ResponseContract<List<string>>
    {
        
    }
}
