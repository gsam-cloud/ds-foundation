using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Services.TimeServices
{
    public class SystemDateTimeProviderService : IFoundationService
    {
        private string DATE_TO_USE = "TODAY";
        public SystemDateTimeProviderService(IConfiguration configuration)
        {
            var token_date = configuration.GetSection("System:Date").Get<string>();
            if (token_date != null)
            {
                this.DATE_TO_USE = token_date;
            }
        }

        public DateTime GetNow()
        {
            DateTime now;
            if (this.DATE_TO_USE.ToUpperInvariant() == "TODAY" || this.DATE_TO_USE.ToUpperInvariant() == "HOY")
            {
                now = DateTime.Now;
            }
            else
            {
                var array = this.DATE_TO_USE.Split('-');
                var tmp = DateTime.Now;
                now = new DateTime(
                    Convert.ToInt32(array[0]),
                    Convert.ToInt32(array[1]),
                    Convert.ToInt32(array[2]),
                    tmp.Hour,
                    tmp.Minute, 
                    tmp.Second,
                    tmp.Millisecond,
                    tmp.Microsecond);
            }
            return now;
        }
    }
}
