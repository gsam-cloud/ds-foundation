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

        /// <summary>
        /// Drops and recreates the database of the connection string. Connects to the <c>postgres</c> maintenance database,
        /// because PostgreSQL cannot drop the database a session is connected to. Fails if other sessions are using it.
        /// </summary>
        public override void Reset()
        {
            var database = QuoteIdentifier(GetDatabaseName());

            using (var target = new Npgsql.NpgsqlConnection(this.connectionString))
            {
                Npgsql.NpgsqlConnection.ClearPool(target);
            }

            var maintenance = new Npgsql.NpgsqlConnectionStringBuilder(this.connectionString) { Database = "postgres" };
            using (var cnn = new Npgsql.NpgsqlConnection(maintenance.ConnectionString))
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
            return "\"" + name.Replace("\"", "\"\"") + "\"";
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
