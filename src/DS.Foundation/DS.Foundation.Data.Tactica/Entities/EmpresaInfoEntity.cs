
namespace DS.Foundation.Data.Tactica.Entities
{
    public class EmpresaInfoEntity
    {
        public string IDEmpresa { get; set; } = String.Empty;
        public string Nombre { get; set; } = String.Empty;
        public DateOnly FechaAlta { get; set; }
        public string Calificacion { get; set; } = String.Empty;
        public string Rubro { get; set; } = String.Empty;
    }
}
