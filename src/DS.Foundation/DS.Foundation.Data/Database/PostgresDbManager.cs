using DS.Foundation.Configuration.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public class PostgresDbManager : AbstractDbManager
    {
        public PostgresDbManager(DatabaseAccessPointOptions dap) : base(dap)
        {
        }

        public override void Execute(string query)
        {
            using (var cnn = new Npgsql.NpgsqlConnection())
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

            using (var cnn = new Npgsql.NpgsqlConnection())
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
            using (var cnn = new Npgsql.NpgsqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "SELECT datname FROM pg_database";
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
            using (var cnn = new Npgsql.NpgsqlConnection())
            {
                cnn.ConnectionString = this.connectionString;
                cnn.Open();

                using (var cmd = cnn.CreateCommand())
                {
                    cmd.CommandText = "SELECT table_name FROM information_schema.tables WHERE table_schema = 'public' AND table_type = 'BASE TABLE'";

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
