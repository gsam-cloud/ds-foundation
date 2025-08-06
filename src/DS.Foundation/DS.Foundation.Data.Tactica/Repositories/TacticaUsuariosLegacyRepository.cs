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
    public class TacticaUsuariosLegacyRepository : Repository<UsuarioTactica>
    {
        public TacticaUsuariosLegacyRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
        }

        public List<UsuarioTactica> GetResponsables()
        {
            var result = new List<UsuarioTactica>();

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
                        $"select " +
                        $"  RecID as IdUSuario, " +
                        $"  IDRol as IdRol, " +
                        $"  IDGrupo as IdGrupo, " +
                        $"  IDContacto as IdContacto, " +
                        $"  Bloqueado, " +
                        $"  Usuario as Nombre " +
                        $"from " +
                        $"  usuarios " +
                        $"where " +
                        $"  RecID  in (select distinct IdUsuario from responsables)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new UsuarioTactica();
                                entity.IdUsuario = reader.GetString("IdUsuario");
                                entity.Nombre = reader.GetString("Nombre");
                                entity.IdContacto = reader.IsDBNull(reader.GetOrdinal("IdContacto"))
                                    ? ""
                                    : reader.GetString("IdContacto");
                                entity.IdGrupo = reader.GetString("IdGrupo");
                                entity.IdRol = reader.GetString("IdRol");
                                entity.Bloqueado = reader.GetInt32("Bloqueado");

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
            return result.OrderBy(x => x.Nombre).ToList();
        }

        public List<UsuarioTactica> GetUsuarios()
        {
            var result = new List<UsuarioTactica>();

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
                        $"select " +
                        $"  RecID as IdUSuario, " +
                        $"  IDRol as IdRol, " +
                        $"  IDGrupo as IdGrupo, " +
                        $"  IDContacto as IdContacto, " +
                        $"  Bloqueado, " +
                        $"  Usuario as Nombre " +
                        $"from " +
                        $"  usuarios ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new UsuarioTactica();
                                entity.IdUsuario = reader.GetString("IdUsuario");
                                entity.Nombre = reader.GetString("Nombre");
                                entity.IdContacto = reader.IsDBNull(reader.GetOrdinal("IdContacto"))
                                    ? ""
                                    : reader.GetString("IdContacto");
                                entity.IdGrupo = reader.GetString("IdGrupo");
                                entity.IdRol = reader.GetString("IdRol");
                                entity.Bloqueado = reader.GetInt32("Bloqueado");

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
            return result.OrderBy(x => x.Nombre).ToList();
        }

        public List<RolTactica> GetRoles()
        {
            var result = new List<RolTactica>();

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
                        $"select " +
                        $"  RecID as IdRol, " +
                        $"  Nombre " +
                        $"from " +
                        $"  rol ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new RolTactica();
                                entity.IdRol = reader.GetString("IdRol");
                                entity.Nombre = reader.GetString("Nombre");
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
            return result.OrderBy(x => x.Nombre).ToList();
        }

    }
}
