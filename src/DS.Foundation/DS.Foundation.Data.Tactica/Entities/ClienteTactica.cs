using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class ClienteTactica
    {
        public string RecID { get; set; } = "";
        public string IDEmpresa { get; set; } = "";
        public string IDResponsable { get; set; } = "";
        public string Empresa { get; set; } = "";
        public string Calificacion { get; set; } = "";
        public string Pais { get; set; } = "";
        public string Provincia { get; set; } = "";
        public string Municipio { get; set; } = "";
        public string Localidad { get; set; } = "";
        public string Barrio { get; set; } = "";
        public string Calle { get; set; } = "";
        public string Numero { get; set; } = "";
        public string Piso { get; set; } = "";

        public string Depto { get; set; } = "";

        public string UnidadFuncional { get; set; } = "";
        public string CodigoPostal { get; set; } = "";

        public string TelPais { get; set; } = "";

        public string TelCiudad { get; set; } = "";

        public string TelNumero { get; set; } = "";
        public string SitioWeb { get; set; } = "";
    }
}
