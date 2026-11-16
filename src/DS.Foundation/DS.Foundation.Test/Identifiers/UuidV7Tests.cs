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

        [Fact]
        public void Create_GeneratesUniqueIds()
        {
            var ids = new HashSet<Guid>();
            for (var i = 0; i < 10000; i++)
            {
                ids.Add(UuidV7.Create());
            }

            Assert.Equal(10000, ids.Count);
        }

        [Fact]
        public void Create_DoesNotFillTheRandomBitsWithASequentialCounter()
        {
            var ids = new List<Guid>();
            for (var i = 0; i < 512; i++)
            {
                ids.Add(UuidV7.Create());
            }

            var deltas = new List<uint>();
            for (var i = 1; i < ids.Count; i++)
            {
                var previous = BitConverter.ToUInt32(ids[i - 1].ToByteArray(), 12);
                var current = BitConverter.ToUInt32(ids[i].ToByteArray(), 12);
                deltas.Add(current - previous);
            }

            // A counter incremented once per call would make almost every delta 1.
            var sequential = deltas.Count(delta => delta == 1u);
            Assert.True(sequential < deltas.Count / 4, $"{sequential} of {deltas.Count} deltas were 1.");
        }
    }
}