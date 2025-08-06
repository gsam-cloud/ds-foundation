using DS.Foundation.Configuration.Options;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica
{
    public class Repository<T> where T : class
    {
        protected DatabaseAccessPointOptions dap;
        protected DataFilterOptions options;

        public Repository(DatabaseAccessPointOptions dap, DataFilterOptions options)
        {
            this.dap = dap;
            this.options = options;
        }

        protected virtual T Map(MySqlDataReader reader)
        {
            // This method should be overridden in derived classes to map the data reader to the entity type T
            throw new NotImplementedException("Map method must be implemented in derived class.");
        }
        protected List<T> ExecuteQuery(string query)
        {
            var result = new List<T>();
            // Create a connection object
            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();
                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = Map(reader);
                                result.Add(entity);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any errors that may have occurred
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
            return result;
        }

    }
}
