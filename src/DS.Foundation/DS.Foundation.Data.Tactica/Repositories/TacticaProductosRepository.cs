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
    public class TacticaProductosRepository : Repository<ProductoTactica>
    {
        public TacticaProductosRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
        }

        public List<ProductoTactica> GetAllRaw()
        {
            string query =
                $"SELECT RecID, Codigo, Descripcion, Fabricante, Inhabilitado, " +
                $"          IDTasaIVAVentas, TipoProducto, TipoImpuesto, Descuento, IDCarpeta " +
                $"FROM productos ";
            var result = this.ExecuteQuery(query);
            return result;
        }
        public List<ProductoTactica> GetAll()
        {
            string query =
                $"SELECT RecID, Codigo, Descripcion, Fabricante, Inhabilitado, " +
                $"          IDTasaIVAVentas, TipoProducto, TipoImpuesto, Descuento, IDCarpeta " +
                $"FROM productos " +
                $"WHERE Estado = 0 AND Inhabilitado = 0 ";

            if (options != null && options.Filters != null && options.Filters.ContainsKey("productos"))
            {
                var tipoProductoFilter = options.Filters["productos"];
                query += $"AND {tipoProductoFilter.Key} <> '{tipoProductoFilter.Value}' ";
            }

            var result = this.ExecuteQuery(query);
            return result;
        }

        public List<ProductoTactica> GetProductosPublicados()
        {
            var result = new List<ProductoTactica>();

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
                        $"SELECT p.IDCarpeta , p.Codigo " +
                        $"FROM productos p " +
                        $"INNER JOIN info i ON p.RecID = i.IDRef " +
                        $"INNER JOIN arbolcarpetas ac ON ac.RecID = p.IDCarpeta " +
                        $"WHERE I.Campo1 = 'S';";

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new ProductoTactica();
                                entity.Codigo = reader.GetString("Codigo");
                                entity.IDCarpeta = reader.GetString("IDCarpeta");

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


        public List<ProductoConPreciosTactica> GetProductosConPrecios()
        {
            var result = new List<ProductoConPreciosTactica>();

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
                        $"`productos`.`codigo`," +
                        $"`productos`.`descripcion`," +
                        $"`productos`.`fabricante`," +
                        $"`productos`.`tipoproducto`," +
                        $"`productosstock`.`peso`," +
                        $"`productos`.`fechacreacion`," +
                        $"`productos`.`inhabilitado`," +
                        $"`productos`.`codbarras` AS `CodigoBarras`," +
                        $"`productos`.`fechavalidez`," +
                        $"`productosprecios`.`precio` AS `PrecioLista1`," +
                        $"`productosprecios1`.`precio` AS `PrecioLista2`," +
                        $"`productosprecios2`.`precio` AS `PrecioLista3`," +
                        $"`productosprecios3`.`precio` AS `PrecioLista4`," +
                        $"`productosprecios4`.`precio` AS `PrecioLista5`," +
                        $"`productosprecios5`.`precio` AS `PrecioLista6` " +
                        $"FROM ((((((((`productos` INNER JOIN `arbolcarpetas` ON (`arbolcarpetas`.`recid`=`productos`.`idcarpeta`)) " +
                        $"INNER JOIN `productosprecios` ON (`productosprecios`.`idproducto`=`productos`.`recid` AND `productosprecios`.`nrolista`=1)) " +
                        $"INNER JOIN `productosstock` ON (`productosstock`.`idproducto`=`productos`.`recid`)) " +
                        $"INNER JOIN `productosprecios` `productosprecios1` ON (`productosprecios1`.`idproducto`=`productos`.`recid` AND `productosprecios1`.`nrolista`=2)) " +
                        $"INNER JOIN `productosprecios` `productosprecios2` ON (`productosprecios2`.`idproducto`=`productos`.`recid` AND `productosprecios2`.`nrolista`=3)) " +
                        $"INNER JOIN `productosprecios` `productosprecios3` ON (`productosprecios3`.`idproducto`=`productos`.`recid` AND `productosprecios3`.`nrolista`=4)) " +
                        $"INNER JOIN `productosprecios` `productosprecios4` ON (`productosprecios4`.`idproducto`=`productos`.`recid` AND `productosprecios4`.`nrolista`=5)) " +
                        $"INNER JOIN `productosprecios` `productosprecios5` ON (`productosprecios5`.`idproducto`=`productos`.`recid` AND `productosprecios5`.`nrolista`=6))";

                    // Create a command object
                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Execute the query and get a data reader
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            // Read the data
                            while (reader.Read())
                            {
                                var entity = new ProductoConPreciosTactica();
                                entity.Codigo = reader.GetString("Codigo");
                                entity.Descripcion = reader.GetString("Descripcion");
                                entity.Peso = reader.GetDecimal("Peso");
                                entity.Inhabilitado = reader.GetInt32("Inhabilitado");
                                entity.CodigoBarras = reader.GetString("CodigoBarras");
                                entity.PrecioLista1 = reader.GetDecimal("PrecioLista1");
                                entity.PrecioLista2 = reader.GetDecimal("PrecioLista2");
                                entity.PrecioLista3 = reader.GetDecimal("PrecioLista3");
                                entity.PrecioLista4 = reader.GetDecimal("PrecioLista4");
                                entity.PrecioLista5 = reader.GetDecimal("PrecioLista5");
                                entity.PrecioLista6 = reader.GetDecimal("PrecioLista6");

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


        protected override ProductoTactica Map(MySqlDataReader reader)
        {
            var entity = new ProductoTactica();
            entity.RecID = reader.GetString("RecID");
            entity.Codigo = reader.GetString("Codigo");
            entity.Descripcion = reader.GetString("Descripcion");
            entity.Fabricante = reader.GetString("Fabricante");
            entity.TipoProducto = reader.GetString("TipoProducto");
            entity.IDTasaIVAVentas = reader.GetString("IDTasaIVAVentas");
            entity.IDCarpeta = reader.GetString("IDCarpeta");
            entity.TipoImpuesto = reader.IsDBNull(reader.GetOrdinal("TipoImpuesto"))
                ? 0
                : reader.GetInt32(reader.GetOrdinal("TipoImpuesto"));
            entity.Descuento = reader.GetDecimal("Descuento");
            entity.Inhabilitado = reader.GetInt32("Inhabilitado");
            return entity;
        }


    }
}
