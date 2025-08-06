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
    public class TacticaClientesRepository : Repository<ClienteTactica>
    {

        public TacticaClientesRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
            
        }

        public List<ClienteTactica> GetAllWithRemitosSince(DateTime date, bool soloConResponsableAsignado = false)
        {
            var result = new List<ClienteTactica>();

            // Create a connection object
            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();
                    //Console.WriteLine("Connection successful!");

                    var fecha_texto = date.ToString("yyyyMMdd");

                    // Define the query to execute
                    string query =
                        $"SELECT " +
                            $"empresas.RecID, " +
                            $"empresas.IDEmpresa, " +
                            $"responsables.IDUsuario as IDResponsable, " +
                            $"empresas.Empresa, " +
                            $"empresas.Calificacion, " +
                            $"direcciones.pais AS Pais, " +
                            $"direcciones.provincia AS Provincia, " +
                            $"direcciones.ciudad AS Municipio, " +
                            $"direcciones.localidad AS Localidad, " +
                            $"direcciones.barrio AS Barrio, " +
                            $"direcciones.calle AS Calle, " +
                            $"direcciones.numero AS Numero, " +
                            $"direcciones.piso AS Piso, " +
                            $"direcciones.dto AS Depto, " +
                            $"direcciones.torre AS UnidadFuncional, " +
                            $"direcciones.cp AS CodigoPostal, " +
                            $"direcciones.codpais AS TelPais, " +
                            $"direcciones.codciudad AS TelCiudad, " +
                            $"empresas.SitioWeb , " +
                            $"COALESCE(telefonos.numero,'') AS TelNumero " +
                        $"FROM empresas LEFT JOIN direcciones ON (direcciones.idref=empresas.idempresa AND direcciones.defecto=1) " +
                        $"LEFT JOIN telefonos ON (telefonos.iddireccion=direcciones.recid AND telefonos.tipo=5 AND telefonos.defecto=1) " +
                        $"LEFT JOIN responsables ON (responsables.idref=empresas.idempresa) " +
                        $"WHERE empresas.idempresa in (SELECT distinct empresas.IDEmpresa " +
                        $"FROM remitos LEFT JOIN fiscal ON fiscal.RecID=remitos.idfiscal " +
                        $"LEFT JOIN empresas ON empresas.IDEmpresa=fiscal.IDref " +
                        $"WHERE remitos.FechaEmision > '{fecha_texto}') " +
                        $"AND empresas.empresa not like 'JUMBALAY -%'";

                    if (soloConResponsableAsignado)
                    {
                        query += " AND responsables.IDUsuario IS NOT NULL";
                    }

                    //.Where(x => !x.Empresa.StartsWith("JUMBALAY -")).ToList()

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new ClienteTactica();
                                entity.RecID = reader.GetString("RecID");
                                entity.IDEmpresa = reader.GetString("IDEmpresa");
                                entity.IDResponsable = reader.GetString("IDResponsable");
                                entity.Empresa = reader.GetString("Empresa");
                                entity.Calificacion = reader.GetString("Calificacion");
                                entity.Pais = reader.GetString("Pais");
                                entity.Provincia = reader.GetString("Provincia");
                                entity.Municipio = reader.GetString("Municipio");
                                entity.Localidad = reader.GetString("Localidad");
                                entity.Barrio = reader.GetString("Barrio");
                                entity.Calle = reader.GetString("Calle");
                                entity.Numero = reader.GetString("Numero");
                                entity.Piso = reader.GetString("Piso");
                                entity.Depto = reader.GetString("Depto");
                                entity.UnidadFuncional = reader.GetString("UnidadFuncional");
                                entity.CodigoPostal = reader.GetString("CodigoPostal");
                                entity.TelPais = reader.GetString("TelPais");
                                entity.TelCiudad = reader.GetString("TelCiudad");
                                entity.TelNumero = reader.GetString("TelNumero");
                                entity.SitioWeb = reader.GetString("SitioWeb");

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

        public List<FacturaPorCliente> GetUltimaFacturaPorCliente(List<ClienteTactica> clientes)
        {
            var result = new List<FacturaPorCliente>();

            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    connection.Open();

                    foreach (var cliente in clientes)
                    {
                        string query = $"SELECT " +
                        $"f.FechaEmision " +
                        $"FROM facturas f " +
                        $"INNER JOIN contactos c ON f.IDRef = c.IDContacto " +
                        $"WHERE c.IDEmpresa = @id " +
                        $"ORDER BY f.FechaEmision DESC " +
                        $"LIMIT 1";

                        using (var command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", cliente.IDEmpresa);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    result.Add(new FacturaPorCliente
                                    {
                                        IDEmpresa = cliente.IDEmpresa,
                                        FechaEmision = reader.GetDateTime("FechaEmision")
                                    });
                                }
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

        /// <summary>
        /// Son los clientes que se consideran Puntos De Venta autorizados de la marca Jumbalay
        /// </summary>
        /// <returns></returns>
        public List<ClienteTactica> GetPuntosDeVenta()
        {
            var result = new List<ClienteTactica>();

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
                        $"SELECT " +
                            $"empresas.RecID, " +
                            $"empresas.IDEmpresa, " +
                            $"empresas.Empresa, " +
                            $"direcciones.pais AS Pais, " +
                            $"direcciones.provincia AS Provincia, " +
                            $"direcciones.ciudad AS Municipio, " +
                            $"direcciones.localidad AS Localidad, " +
                            $"direcciones.barrio AS Barrio, " +
                            $"direcciones.calle AS Calle, " +
                            $"direcciones.numero AS Numero, " +
                            $"direcciones.piso AS Piso, " +
                            $"direcciones.dto AS Depto, " +
                            $"direcciones.torre AS UnidadFuncional, " +
                            $"direcciones.cp AS CodigoPostal, " +
                            $"direcciones.codpais AS TelPais, " +
                            $"direcciones.codciudad AS TelCiudad, " +
                            $"empresas.SitioWeb , " +
                            $"COALESCE(telefonos.numero,'') AS TelNumero " +
                        $"FROM empresas LEFT JOIN direcciones ON (direcciones.idref=empresas.idempresa AND direcciones.defecto=1) " +
                        $"LEFT JOIN telefonos ON (telefonos.iddireccion=direcciones.recid AND telefonos.tipo=5 AND telefonos.defecto=1) " +
                        $"LEFT JOIN responsables ON (responsables.idref=empresas.idempresa) " +
                        $"WHERE empresa LIKE 'PDV -%'";

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new ClienteTactica();
                                entity.RecID = reader.GetString("RecID");
                                entity.IDEmpresa = reader.GetString("IDEmpresa");
                                entity.Empresa = reader.GetString("Empresa");
                                entity.Pais = reader.GetString("Pais");
                                entity.Provincia = reader.GetString("Provincia");
                                entity.Municipio = reader.GetString("Municipio");
                                entity.Localidad = reader.GetString("Localidad");
                                entity.Barrio = reader.GetString("Barrio");
                                entity.Calle = reader.GetString("Calle");
                                entity.Numero = reader.GetString("Numero");
                                entity.Piso = reader.GetString("Piso");
                                entity.Depto = reader.GetString("Depto");
                                entity.UnidadFuncional = reader.GetString("UnidadFuncional");
                                entity.CodigoPostal = reader.GetString("CodigoPostal");
                                entity.TelPais = reader.GetString("TelPais");
                                entity.TelCiudad = reader.GetString("TelCiudad");
                                entity.TelNumero = reader.GetString("TelNumero");
                                entity.SitioWeb = reader.GetString("SitioWeb");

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


    }
}
