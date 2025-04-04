using DS.Foundation.Configuration.Options;
using DS.Foundation.Configuration.Options.DataIntegration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public class DatabaseAccessPointFactory
    {
        public DatabaseAccessPointOptions CreateFrom(DataStoreOptions options)
        {
            DatabaseAccessPointOptions dap = null!;
            if (options.Type == DataStoreTypeEnum.Database)
            {
                dap = new DatabaseAccessPointOptions();
                dap.Engine = DS.Foundation.Configuration.DbEngine.MySql;
                dap.ConnectionString =
                    $"Server={options.Host};" +
                    $"Port={options.Port};" +
                    $"Database={options.Path};" +
                    $"Uid={options.Security.Username};" +
                    $"Pwd={options.Security.Password}";
            }
            return dap;
        }
    }
}
