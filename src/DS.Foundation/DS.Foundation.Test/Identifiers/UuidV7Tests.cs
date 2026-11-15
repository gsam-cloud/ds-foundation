using DS.Foundation.Identifiers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DS.Foundation.Test.Identifiers
{
    public class UuidV7Tests
    {
        [Fact]
        public void Create_ProducesVersion7AndRfcVariant()
        {
            var id = UuidV7.Create();

            Assert.True(UuidV7.IsUuidV7(id));
        }

        [Fact]
        public void Create_GeneratesTemporallyOrderedIds()
        {
            var ids = new List<Guid>();
            for (var i = 0; i < 32; i++)
            {
                ids.Add(UuidV7.Create());
            }

            var ordered = ids.OrderBy(x => x).ToList();
            Assert.Equal(ids, ordered);
        }

        [Fact]
        public void IsUuidV7_RejectsVersion4Guids()
        {
            Assert.False(UuidV7.IsUuidV7(Guid.NewGuid()));
        }
    }
}