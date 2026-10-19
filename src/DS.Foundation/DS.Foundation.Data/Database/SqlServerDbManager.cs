using DS.Foundation.Configuration.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public class SqlServerDbManager : AbstractDbManager
    {
        public SqlServerDbManager(DatabaseAccessPointOptions dap) : base(dap)
        {
        }
        public override void Execute(string query)
        {
            using (var cnn = new Microsoft.Data.SqlClient.SqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.ExecuteNonQuery();
                    cnn.Close();
                }
            }
        }

        /// <summary>
        /// Drops and recreates the database of the connection string. Connects to <c>master</c>, because SQL Server
        /// cannot drop the database a session is using. Fails if other sessions are using it.
        /// </summary>
        public override void Reset()
        {
            var database = QuoteIdentifier(GetDatabaseName());

            using (var target = new Microsoft.Data.SqlClient.SqlConnection(this.connectionString))
            {
                Microsoft.Data.SqlClient.SqlConnection.ClearPool(target);
            }

            var master = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(this.connectionString) { InitialCatalog = "master" };
            using (var cnn = new Microsoft.Data.SqlClient.SqlConnection(master.ConnectionString))
            {
                cnn.Open();

                using (var drop = cnn.CreateCommand())
                {
                    drop.CommandText = $"DROP DATABASE IF EXISTS {database}";
                    drop.ExecuteNonQuery();
                }

                using (var create = cnn.CreateCommand())
                {
                    create.CommandText = $"CREATE DATABASE {database}";
                    create.ExecuteNonQuery();
                }
            }
        }

        internal static string QuoteIdentifier(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        public override List<string> ListDatabases()
        {
            var result = new List<string>();
            using (var cnn = new Microsoft.Data.SqlClient.SqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "SELECT name FROM sys.databases";
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string databaseName = reader.GetString(0); // tiene 1 sola columna
                        result.Add(databaseName);
                    }
                }
                cnn.Close();
            }
            return result;
        }

        public override List<string> ListTables()
        {
            var result = new List<string>();
            using (var cnn = new Microsoft.Data.SqlClient.SqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "SELECT name FROM sys.tables";
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string databaseName = reader.GetString(0); // tiene 1 sola columna
                        result.Add(databaseName);
                    }
                }
                cnn.Close();
            }
            return result;
        }
    }
}
