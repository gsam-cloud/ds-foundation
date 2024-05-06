using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration
{
    public enum DbEngine : byte
    {
        SqlServer = 1,
        Postgres = 2,
        MySql = 3,
        SQLite = 4,
    }
}
