using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Auth
{
    public class WebApiAuthDataDto
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string refresh_token { get; set; }
        public string issued { get; set; }
        public string expires { get; set; }
        public string refreshexpires { get; set; }
    }
}
