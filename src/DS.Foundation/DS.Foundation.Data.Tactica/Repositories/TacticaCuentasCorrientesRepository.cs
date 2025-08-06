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
    public class TacticaCuentasCorrientesRepository : Repository<CuentasCorrientesTactica>
    {

        public TacticaCuentasCorrientesRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
        }

        public List<CuentasCorrientesTactica> GetAllSaldosCuentasCorrientes(string IdResponsable = "")
        {
            var result = new List<CuentasCorrientesTactica>();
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
$@"
SELECT 
    e.IdEmpresa as Codigo, 
    e.Empresa as Empresa, 
    ROUND(cc.Saldo, 2) as Saldo, 
    u.RecID AS IdUsuario, 
    u.Usuario AS Responsable, 
    com.FormaPago as FormaPago
FROM (
    SELECT 
        CASE 
            WHEN cc.Tipo IN (0, 1, 2) THEN ef.IdEmpresa
            WHEN cc.Tipo = 3 THEN er.IdEmpresa 
            WHEN cc.Tipo IN (4, 9, 10) THEN efis.IdEmpresa
            WHEN cc.Tipo IN (5, 6, 7) THEN ec.IdEmpresa 
            WHEN cc.Tipo = 8 THEN ep.IdEmpresa 
            ELSE efis.IdEmpresa 
        END AS IdEmpresa,  
        SUM(cc.Importe1) AS Saldo
    FROM cuentascorrientes cc
    LEFT JOIN recibos r ON cc.IDRef = r.RecID
    LEFT JOIN contactos crec ON crec.idcontacto = r.idref
    LEFT JOIN empresas er ON er.idempresa = crec.idempresa

    LEFT JOIN pagos p ON cc.IDRef = p.RecID
    LEFT JOIN contactos cpag ON cpag.idcontacto = p.idref
    LEFT JOIN empresas ep ON ep.idempresa = cpag.idempresa

    LEFT JOIN compras c ON cc.IDRef = c.RecID
    LEFT JOIN contactos ccomp ON ccomp.idcontacto = c.idref
    LEFT JOIN empresas ec ON ec.idempresa = ccomp.idempresa

    LEFT JOIN facturas f ON cc.IDRef = f.RecID
    LEFT JOIN contactos cfac ON cfac.idcontacto = f.idref
    LEFT JOIN empresas ef ON ef.idempresa = cfac.idempresa

    LEFT JOIN fiscal fs ON cc.idfiscal = fs.recid
    LEFT JOIN empresas efis ON fs.idref = efis.idempresa 

    GROUP BY IdEmpresa
) cc  
INNER JOIN empresas e ON cc.IdEmpresa = e.IdEmpresa 
INNER JOIN contactos c ON c.idempresa = e.idempresa 
INNER JOIN comercial com ON com.idref = e.idempresa 
LEFT JOIN responsables r ON r.idref = e.idempresa 
LEFT JOIN usuarios u ON u.recid = r.idusuario 
WHERE u.RecID = '{IdResponsable}'
ORDER BY e.IdEmpresa;
";
                    // Execute the query and read the results
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cuentaCorriente = new CuentasCorrientesTactica()
                            {
                                ID = reader["Codigo"].ToString() ?? "",
                                Empresa = reader["Empresa"].ToString() ?? "",
                                Saldo = reader.GetDecimal("Saldo"),
                                Responsable = reader["Responsable"].ToString() ?? "",
                                CondicionPago = reader["FormaPago"].ToString() ?? ""
                            };
                            result.Add(cuentaCorriente);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            return result;
        }
    }
}
