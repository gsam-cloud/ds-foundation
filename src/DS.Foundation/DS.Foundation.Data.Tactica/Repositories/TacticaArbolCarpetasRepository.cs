using DS.Foundation.Configuration.Options;
using DS.Foundation.Data.Tactica.Entities;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Repositories
{
    public class TacticaArbolCarpetasRepository : Repository<ArbolCarpetas>
    {
        public TacticaArbolCarpetasRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {

        }
        public List<ArbolCarpetas> GetCarpetas(int tipo)
        {
            var result = new List<ArbolCarpetas>();

            // Create a connection object
            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();
                    //Console.WriteLine("Connection successful!");

                    // Define the query to execute
                    string query = $"SELECT * FROM arbolcarpetas WHERE tipo={tipo}";

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new ArbolCarpetas();
                                entity.RecID = reader.GetString("RecID");
                                entity.Nombre = reader.GetString("Nombre");
                                entity.Tipo = reader.GetInt32("Tipo");
                                entity.Orden = reader.GetInt32("Orden");
                                entity.IDPadre = reader.GetString("IDPadre");
                                entity.Nivel = reader.GetInt32("Nivel");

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
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        public List<ArbolCarpetas> GetFamilias()
        {
            return GetCarpetas(1);
        }

        public List<string> GetFamiliasPublicadas()
        {
            var result = new List<string>();

            // Create a connection object
            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();
                    //Console.WriteLine("Connection successful!");

                    // Define the query to execute
                    string query =
                        $"SELECT DISTINCT ac.RecID " +
                        $"FROM productos p " +
                        $"INNER JOIN info i ON p.RecID = i.IDRef " +
                        $"INNER JOIN arbolcarpetas ac ON ac.RecID = p.IDCarpeta " +
                        $"WHERE i.Campo1 = 'S' AND p.Inhabilitado = 0";

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                result.Add(reader.GetString("RecID"));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any errors that may have occurred
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
    }
}
