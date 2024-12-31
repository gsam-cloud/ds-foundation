using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Log
{
    public class WebApiStatistic
    {
        public string Endpoint { get; set; } = "";
        public int Duration { get; set; }
    }
}
