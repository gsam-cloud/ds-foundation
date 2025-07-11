using DS.Foundation.Configuration.Options;
using DS.Foundation.Data.Tactica.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica
{
    public class TacticaDataContext
    {
        protected DatabaseAccessPointOptions dap;
        protected DataFilterOptions options;

        public TacticaIvasRepository Ivas { get; private set; } = null!;
        public TacticaPreciosRepository Precios { get; private set; } = null!;
        public TacticaProductosRepository Productos { get; private set; } = null!;
        public TacticaClientesRepository Clientes { get; private set; } = null!;
        public TacticaCuentasCorrientesRepository CuentasCorrientes { get; private set; } = null!;
        public TacticaUsuariosRepository Usuarios { get; private set; } = null!;
        public TacticaUsuariosLegacyRepository UsuariosLegacy { get; private set; } = null!;
        public TacticaAvanceVentasRepository AvanceVentas { get; private set; } = null!;
        public TacticaArbolCarpetasRepository ArbolCarpetas { get; private set; } = null!;

        public TacticaDataContext(DatabaseAccessPointOptions dap, DataFilterOptions options)
        {
            this.dap = dap;
            this.options = options;

            this.Ivas = new TacticaIvasRepository(dap, options);
            this.Productos = new TacticaProductosRepository(dap, options);
            this.Precios = new TacticaPreciosRepository(dap, options);
            this.Clientes = new TacticaClientesRepository(dap, options);
            this.CuentasCorrientes = new TacticaCuentasCorrientesRepository(dap, options);
            this.Usuarios = new TacticaUsuariosRepository(dap, options);
            this.UsuariosLegacy = new TacticaUsuariosLegacyRepository(dap, options);
            this.AvanceVentas = new TacticaAvanceVentasRepository(dap, options);
            this.ArbolCarpetas = new TacticaArbolCarpetasRepository(dap, options);
        }

    }
}
