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
    public class TacticaPreciosRepository : Repository<PrecioTactica>
    {
        public TacticaPreciosRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {

        }
        public List<PrecioTactica> GetAll()
        {
            string query =
                $"SELECT pp.RecID, pp.IDProducto, p.Codigo, pp.NroLista, pp.Precio, pp.Costo " +
                $"FROM productosprecios pp INNER JOIN productos p on p.RecID = pp.IDProducto  " +
                $"WHERE Inhabilitado = 0 AND Estado = 0 ";
            var result = this.ExecuteQuery(query);
            return result;
        }

        protected override PrecioTactica Map(MySqlDataReader reader)
        {
            var entity = new PrecioTactica();
            entity.RecID = reader.GetString("RecID");
            entity.IDProducto = reader.GetString("IDProducto");
            entity.Codigo = reader.GetString("Codigo");
            entity.NroLista = reader.GetInt32("NroLista");
            entity.Precio = reader.GetDecimal("Precio");
            entity.Costo = reader.GetDecimal("Costo");
            return entity;
        }
    }
}
