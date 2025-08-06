
using Microsoft.IdentityModel.Tokens;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class EmpresaInfoEntity
    {
        public string IDEmpresa { get; set; } = "";
        public string Nombre { get; set; } = "";
        public System.DateTime FechaAlta { get; set; }
        public string Calificacion { get; set; } = "";
        public string Rubro { get; set; } = "";
    }
}
