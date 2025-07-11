
namespace DS.Foundation.Data.Tactica.Entities
{
    public class CuentasCorrientesTactica
    {
        public string ID { get; set; } = "";
        public string CondicionPago { get; set; } = "";
        public string Empresa { get; set; } = "";
        public string Responsable { get; set; } = "";
        public decimal Saldo { get; set; }
        public int CantidadComentarios { get; set; } = 0;
        public string UltimoMensaje { get; set; } = "";
    }
}