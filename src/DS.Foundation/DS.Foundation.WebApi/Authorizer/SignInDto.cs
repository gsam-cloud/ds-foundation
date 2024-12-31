using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Authorizer
{
    public class SignInDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
