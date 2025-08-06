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
    public class TacticaUsuariosRepository : Repository<UsuarioTactica>
    {
        public TacticaUsuariosRepository(DatabaseAccessPointOptions dap, DataFilterOptions options) : base(dap, options)
        {
        }

        public List<UsuarioTactica> GetResponsables()
        {
            string query =
                        $"select " +
                        $"  RecID as IdUSuario, " +
                        $"  Usuario as Nombre " +
                        $"from " +
                        $"  usuarios " +
                        $"where " +
                        $"  RecID  in (select distinct IdUsuario from responsables)";

            var result = this.ExecuteQuery(query);

            return result.OrderBy(x => x.Nombre).ToList();
        }

        protected override UsuarioTactica Map(MySqlDataReader reader)
        {
            var entity = new UsuarioTactica();
            entity.IdUsuario = reader.GetString("IdUsuario");
            entity.Nombre = reader.GetString("Nombre");
            return entity;
        }

    }
}
