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
    public class TacticaAvanceVentasRepository : Repository<AvanceVentaEntity>
    {
        public TacticaAvanceVentasRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {

        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="IdFiltroResponsable"></param>
        /// <returns></returns>
        public List<AvanceVentaEntity> GetAvanceVentas(string IdFiltroResponsable, string fechaDesdeKey, string fechaHastaKey)
        {
            var result = new List<AvanceVentaEntity>();

            string fechaDesde = fechaDesdeKey.Replace("_", "") + "01"; //"20250401"
            //string fechaHasta = fechaHastaKey.Replace("_", "") + (fechaHastaKey.); //"20250431"

            string[] fechaDesdePartes = fechaHastaKey.Split('_');
            int ultimoDia = DateTime.DaysInMonth(int.Parse(fechaDesdePartes[0]), int.Parse(fechaDesdePartes[1]));
            string fechaHasta = fechaDesdePartes[0] + fechaDesdePartes[1] + ultimoDia.ToString("00");


            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    connection.Open();

                    /*
                     facturas.estado:
                        0 THEN 'Pendiente'
                        1 THEN 'Cobrado'
                        2 THEN 'Anulado'
                        3 THEN 'A Autorizar'
                        4 THEN 'Rechazado'
                        5 THEN 'Imputado'
                        6 THEN 'Cancelado'
                     */

                    var query = $"SELECT DISTINCT IDEmpresa, IDUsuario, IDProducto, YEAR, MONTH, Importe FROM ( " +
                        $"SELECT `empresas`.`IDEmpresa`, `facturasitems`.`IDProducto`, YEAR(`facturas`.`fechaemision`) AS `year`, MONTH(`facturas`.`fechaemision`) AS `month`, " +
                        $"SUM(CASE facturas.Tipo WHEN 1 THEN -1 ELSE 1 END * facturasitems.ImportePrecio1*((100-facturasitems.Descuento)/100)*((100-facturas.Descuento)/100)) AS Importe " +

                        $"FROM (((`empresas` " +
                        $"INNER JOIN `contactos` ON (`contactos`.`idempresa`=`empresas`.`idempresa`)) " +
                        $"INNER JOIN `facturas` ON (`facturas`.`idref`=`contactos`.`idcontacto`)) " +
                        $"INNER JOIN `facturasitems` ON (`facturasitems`.`idfactura`=`facturas`.`recid`)) " +
                        $"WHERE facturas.estado IN (0, 1, 5) AND " +
                        $"facturas.fechaemision >= '{fechaDesde}' AND facturas.fechaemision <= '{fechaHasta}'  " +

                        $"GROUP BY `empresas`.`IDEmpresa`, `facturasitems`.`IDProducto`, YEAR(`facturas`.`fechaemision`), MONTH(`facturas`.`fechaemision`)) avance " +

                        $"INNER JOIN responsables r on avance.IDEmpresa = r.IDRef " +
                        $"WHERE r.IDUsuario = '{IdFiltroResponsable}'";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var entity = new AvanceVentaEntity();
                                entity.IDEmpresa = reader.GetString("IDEmpresa");
                                entity.IDProducto = reader.GetString("IDProducto");
                                entity.Year = reader.GetInt32("Year");
                                entity.Month = reader.GetInt32("Month");
                                entity.Importe = reader.GetDecimal("Importe");

                                result.Add(entity);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al obtener avance de ventas: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }

            return result;
        }

        public Dictionary<string, EmpresaInfoEntity> GetAvanceEmpresas(List<string> ids)
        {
            var result = new Dictionary<string, EmpresaInfoEntity>();
            if (!ids.Any())
                return result;

            var idsEmpresa = ids.Select(x => $"'{x}'").ToList();
            var filter = string.Join(",", idsEmpresa);

            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    connection.Open();

                    string query =
                        $@"select 
                            e.IDEmpresa, 
                            e.Empresa as Nombre, 
                            e.FechaCreacion as FechaAlta,
                            e.Calificacion as Rubro,
                            c.Descuento as Descuento
                            from empresas e
                            LEFT JOIN comercial c ON c.IDRef = e.IDEmpresa  
                            WHERE e.IDEmpresa IN ({filter})";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var empresa = new EmpresaInfoEntity
                                {
                                    IDEmpresa = reader.GetString("IDEmpresa"),
                                    Nombre = reader.GetString("Nombre"),
                                    FechaAlta = reader.GetDateTime("FechaAlta"),
                                    //Calificacion = reader.GetString("?"),
                                    Rubro = reader.GetString("Rubro"),
                                };

                                // IDEmpresa AS KEY TEMPORALMENTE
                                result.Add(empresa.IDEmpresa, empresa);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al obtener avance de empresas: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }

            return result;
        }

        public Dictionary<string, ProductoTactica> GetAvanceArticulos(List<string> ids)
        {
            var result = new Dictionary<string, ProductoTactica>();
            if (!ids.Any())
                return result;

            var idsProductos = ids.Select(x => $"'{x}'").ToList();
            var filter = string.Join(",", idsProductos);
            using (MySqlConnection connection = new MySqlConnection(dap.ConnectionString))
            {
                try
                {
                    connection.Open();

                    string query =
                        $@"SELECT RecID, Codigo, Descripcion 
                            FROM productos
                            WHERE RecID IN ({filter})";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var producto = new ProductoTactica
                                {
                                    RecID = reader.GetString("RecID"),
                                    Codigo = reader.GetString("Codigo"),
                                    Descripcion = reader.GetString("Descripcion"),
                                };
                                result.Add(producto.RecID, producto);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al obtener diccionario de articulos para reporte de avance de ventas: " + ex.Message);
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
