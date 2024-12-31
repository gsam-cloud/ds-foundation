using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{

    /// <summary>
    /// Este contrato permite especificar los parametros de búsqueda
    /// </summary>
    public class SearchContract
    {

        /// <summary>
        /// Se utiliza para buscar un elemento por Id
        /// </summary>
        public string Id { get; set; } = "";

        /// <summary>
        /// Se utiliza para buscar un elemento por Codigo
        /// </summary>
        public string Code { get; set; } = "";

        /// <summary>
        /// Se utiliza para buscar un elemento por multiples campos considerados campos de texto principales de la entidad, puede ser razon social, contacto, propietario, calle de un cliente o proveedor por ejemplo.
        /// </summary>
        public string Text { get; set; } = "";

        /// <summary>
        /// Se utiliza para incluir en el resultado a los elementos archivados
        /// </summary>
        public bool IncludeArchived { get; set; }

        /// <summary>
        /// Se utiliza para incluir en el resultado a los elementos deshabilitados
        /// </summary>
        public bool IncludeDisabled { get; set; }

        /// <summary>
        /// Se utiliza para incluir en el resultado los elementos eliminados
        /// </summary>
        public bool IncludeDeleted { get; set; }

        /// <summary>
        /// Conjunto de filtros de busqueda que serán aplicados como criterios a cumplir por todos los elementos esperados en el resultado de la busqueda.
        /// </summary>
        public List<SearchFilterContract> Filters { get; set; } = new List<SearchFilterContract>();


    }

    public class SearchFilterContract
    {

        /// <summary>
        /// Nombre del atributo, campo o columna que contiene el valor
        /// </summary>
        public string Field { get; set; } = "";

        /// <summary>
        /// operator to be applied, could be
        /// = : igual
        /// > : mayor
        /// < : menor
        /// => : igual o mayor
        /// =< : igual o menor
        /// 
        /// </summary>
        public string Operator { get; set; } = "";


        /// <summary>
        /// any value in their string representation
        /// </summary>
        public string Value { get; set; } = "";

        public string Type { get; set; } = "";

        /// <summary>
        /// Distinguir minusculas y mayusculas, por defecto no.
        /// </summary>
        public bool CaseSensitive { get; set; }
    }
}
