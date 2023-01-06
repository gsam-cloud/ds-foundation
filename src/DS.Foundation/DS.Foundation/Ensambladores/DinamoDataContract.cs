using System;
using System.Runtime.Serialization;

namespace DS.Foundation.Ensambladores
{
    [DataContract]
    public abstract class DinamoDataContract
    {
        protected DinamoDataContract()
        {
            TimeStamp = DateTime.UtcNow.Ticks;
            EsSoloId = false;
        }

        [DataMember]
        public Int64 TimeStamp { get; set; }

        [DataMember]
        public bool EsSoloId { get; set; }

        [DataMember]
        public Guid Id { get; set; }
    }
}
