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
    public class TacticaIvasRepository : Repository<TasaIvaTactica>
    {
        public TacticaIvasRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
        }

        public List<TasaIvaTactica> GetAll()
        {
            string query = $"select RecID, Valor, Descripcion from tasasiva t";
            var result = this.ExecuteQuery(query);
            return result.OrderBy(x => x.Valor).ToList();
        }

        protected override TasaIvaTactica Map(MySqlDataReader reader)
        {
            var entity = new TasaIvaTactica();
            entity.RecID = reader.GetString("RecID");
            entity.Valor = reader.GetDecimal("Valor");
            entity.Descripcion = reader.GetString("Descripcion");
            return entity;
        }
    }
}
