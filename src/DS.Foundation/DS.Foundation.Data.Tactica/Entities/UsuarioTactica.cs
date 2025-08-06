using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DS.Foundation.Data.Tactica.Entities
{
    public class UsuarioTactica
    {
        public string IdUsuario { get; set; } = "";
        public string IdRol { get; set; } = "";
        public string IdGrupo { get; set; } = "";
        public string IdContacto { get; set; } = "";
        public int Bloqueado { get; set; }
        public string Nombre { get; set; } = "";
    }
}
