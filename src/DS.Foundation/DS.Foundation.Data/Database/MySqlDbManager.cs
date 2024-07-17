using DS.Foundation.Configuration.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public class MySqlDbManager : AbstractDbManager
    {
        public MySqlDbManager(DatabaseAccessPointOptions dap) : base(dap)
        {
        }

        public override void Execute(string query)
        {
            using (var cnn = new MySqlConnector.MySqlConnection())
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

        public override void Reset()
        {
            var currentDatabase = "";

            foreach (var kvp in this.connectionParameters)
            {
                if (kvp.Key.ToLowerInvariant() == "database")
                {
                    currentDatabase = kvp.Value;
                }
            }

            using (var cnn = new MySqlConnector.MySqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                var drop = cnn.CreateCommand();
                drop.CommandText = $"DROP DATABASE IF EXISTS  {currentDatabase}";
                drop.ExecuteNonQuery();

                var create = cnn.CreateCommand();
                create.CommandText = $"CREATE DATABASE {currentDatabase}";
                create.ExecuteNonQuery();

                cnn.Close();
            }
        }

        public override List<string> ListDatabases()
        {
            var result = new List<string>();
            using (var cnn = new MySqlConnector.MySqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "SHOW DATABASES";
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string databaseName = reader.GetString(0); // tiene 1 sola columna
                        Console.WriteLine(databaseName);
                    }
                }
                cnn.Close();
            }
            return result;
        }

        public override List<string> ListTables()
        {
            var result = new List<string>();
            using (var cnn = new MySqlConnector.MySqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = $"SHOW TABLES";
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
