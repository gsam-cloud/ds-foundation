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
        /// <summary>
        /// Reads <c>System:Date</c>: <c>TODAY</c>/<c>HOY</c> for the current date, or a fixed date as <c>yyyy-MM-dd</c>.
        /// When the value is missing or blank (or <paramref name="configuration"/> is null) the current date is used.
        /// </summary>
        /// <param name="configuration">Application configuration.</param>
        public SystemDateTimeProviderService(IConfiguration configuration)
        {
            var token_date = configuration?["System:Date"];
            if (!string.IsNullOrWhiteSpace(token_date))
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
                    tmp.Millisecond);
            }
            return now;
        }
    }
}
