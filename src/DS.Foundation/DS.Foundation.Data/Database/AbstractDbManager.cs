using DS.Foundation.Configuration.Options;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public abstract class AbstractDbManager
    {
        /// <summary>
        /// Connection string parameters. Keys are case-insensitive; values are unquoted.
        /// </summary>
        protected Dictionary<string, string> connectionParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        protected string connectionString = "";

        public AbstractDbManager(DatabaseAccessPointOptions dap)
        {
            this.connectionString = dap.ConnectionString;

            var builder = new DbConnectionStringBuilder { ConnectionString = this.connectionString };
            foreach (string key in builder.Keys)
            {
                this.connectionParameters[key] = Convert.ToString(builder[key]);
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

        internal string GetDatabaseName()
        {
            string database;
            if ((!connectionParameters.TryGetValue("Database", out database) || string.IsNullOrWhiteSpace(database))
                && (!connectionParameters.TryGetValue("Initial Catalog", out database) || string.IsNullOrWhiteSpace(database)))
            {
                throw new InvalidOperationException("The connection string has no 'Database'.");
            }

            return database;
        }
    }
}
