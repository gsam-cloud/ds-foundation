using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class AplicacionActivable
    {
        private static Dictionary<byte, AplicacionActivable> registry = new Dictionary<byte, AplicacionActivable>(0);

        //public static AplicacionActivable UsoInterno = new AplicacionActivable(0, "Uso interno");
        //public static AplicacionActivable GeriAdmin = new AplicacionActivable(1, "GeriAdmin");
        //public static AplicacionActivable InmoAdmin = new AplicacionActivable(2, "InmoAdmin");
        //public static AplicacionActivable DinamoGestion = new AplicacionActivable(3, "DinamoGestion");
        //public static AplicacionActivable AplicacionSatelite = new AplicacionActivable(4, "Aplicaciones Satélite");
        //public static AplicacionActivable DinamoJus = new AplicacionActivable(5, "DinamoJus");

        public byte IdCodificado { get; private set; }
        public string Nombre { get; private set; }

        public AplicacionActivable(byte id, string nombre)
        {
            this.IdCodificado = Codificar(id);
            this.Nombre = nombre;

            //truco medio raro para agregar los objetos creados a un registro estatico
            registry.Add(this.IdCodificado, this);
        }

        private byte Codificar(byte valor)
        {
            byte nibble1 = (byte)(valor & 0x0F);
            byte nibble2 = (byte)(valor & 0xF0);

            byte newnibble1 = (byte)(nibble2 >> 4);
            byte newnibble2 = (byte)(nibble1 << 4);

            byte codificado = (byte)(newnibble1 | newnibble2);

            return codificado;
        }

        public override string ToString()
        {
            return Nombre;
        }

        public static AplicacionActivable GetById(byte idCodificado)
        {
            return registry[idCodificado];
        }

        public static IList<AplicacionActivable> Listar()
        {
            List<AplicacionActivable> list = new List<AplicacionActivable>();
            foreach (var kvp in registry)
            {
                list.Add(kvp.Value);
            }
            return list;
        }
    }
}
