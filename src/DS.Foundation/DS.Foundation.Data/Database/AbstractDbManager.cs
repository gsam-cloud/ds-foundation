using DS.Foundation.Configuration.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public abstract class AbstractDbManager
    {
        protected Dictionary<string, string> connectionParameters = new Dictionary<string, string>();
        protected string connectionString = "";

        public AbstractDbManager(DatabaseAccessPointOptions dap)
        {
            this.connectionString = dap.ConnectionString;
            // RemoveEmptyEntries es necesario porque en el caso de que un campo esté vacío, 
            //  el split genera un empty string y causa index out of bounds
            var parameters = this.connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parameters)
            {
                var k = p.Split('=');
                this.connectionParameters.Add(k[0], k[1]);
            }
        }

        public virtual void Execute(string query)
        {
        }

        public virtual void Reset()
        {
        }

        public virtual List<string> ListDatabases()
        {
            return new List<string>();
        }

        public virtual List<string> ListTables()
        {
            return new List<string>();
        }
    }
}
