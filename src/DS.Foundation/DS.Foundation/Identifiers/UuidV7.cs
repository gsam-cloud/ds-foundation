using System;
using System.Security.Cryptography;

namespace DS.Foundation.Identifiers
{
    /// <summary>
    /// Generates UUID version 7 identifiers (RFC 9562) for environments without <c>Guid.CreateVersion7()</c>.
    /// </summary>
    public static class UuidV7
    {
        const int Version7 = 7;
        const int VariantRfc4122 = 0b10;

        static long lastTimestampMs = -1;
        static ushort sequence;

        /// <summary>
        /// Creates a new UUIDv7 using the current UTC time and a monotonic 12-bit sequence per millisecond.
        /// </summary>
        public static Guid Create()
        {
            long timestampMs;
            ushort seq;
            lock (Sync)
            {
                timestampMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (timestampMs < lastTimestampMs)
                {
                    timestampMs = lastTimestampMs;
                }

                if (timestampMs == lastTimestampMs)
                {
                    sequence++;
                    if (sequence > 0x0FFF)
                    {
                        SpinWaitUntilNextMillisecond(ref timestampMs);
                        sequence = 0;
                    }
                }
                else
                {
                    sequence = 0;
                }

                lastTimestampMs = timestampMs;
                seq = sequence;
            }

            var random = NextRandomUInt64();
            return CreateFromParts(timestampMs, seq, (uint)(random >> 32), (uint)random);
        }

        /// <summary>
        /// Returns <c>true</c> when <paramref name="value"/> has UUID version 7 and the RFC variant.
        /// </summary>
        public static bool IsUuidV7(Guid value)
        {
            var bytes = value.ToByteArray();
            var version = (bytes[7] >> 4) & 0x0F;
            var variant = (bytes[8] >> 6) & 0x03;
            return version == Version7 && variant == VariantRfc4122;
        }

        static readonly object Sync = new object();
        static readonly object RandomSync = new object();
        static readonly RandomNumberGenerator RandomSource = RandomNumberGenerator.Create();

        static ulong NextRandomUInt64()
        {
            var bytes = new byte[8];
            lock (RandomSync)
            {
                RandomSource.GetBytes(bytes);
            }

            return ((ulong)bytes[0] << 56)
                | ((ulong)bytes[1] << 48)
                | ((ulong)bytes[2] << 40)
                | ((ulong)bytes[3] << 32)
                | ((ulong)bytes[4] << 24)
                | ((ulong)bytes[5] << 16)
                | ((ulong)bytes[6] << 8)
                | bytes[7];
        }

        static void SpinWaitUntilNextMillisecond(ref long timestampMs)
        {
            long next;
            do
            {
                next = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
            while (next <= lastTimestampMs);

            timestampMs = next;
        }

        static Guid CreateFromParts(long timestampMs, ushort seq12, uint randMid, uint randLow)
        {
            var o = new byte[16];

            o[0] = (byte)(timestampMs >> 40);
            o[1] = (byte)(timestampMs >> 32);
            o[2] = (byte)(timestampMs >> 24);
            o[3] = (byte)(timestampMs >> 16);
            o[4] = (byte)(timestampMs >> 8);
            o[5] = (byte)timestampMs;

            o[6] = (byte)(0x70 | ((seq12 >> 8) & 0x0F));
            o[7] = (byte)(seq12 & 0xFF);

            o[8] = (byte)(((randMid >> 24) & 0x3F) | 0x80);
            o[9] = (byte)(randMid >> 16);
            o[10] = (byte)(randMid >> 8);
            o[11] = (byte)randMid;

            o[12] = (byte)(randLow >> 24);
            o[13] = (byte)(randLow >> 16);
            o[14] = (byte)(randLow >> 8);
            o[15] = (byte)randLow;

            return FromBigEndianBytes(o);
        }

        static Guid FromBigEndianBytes(byte[] o)
        {
            return new Guid(new byte[]
            {
                o[3], o[2], o[1], o[0],
                o[5], o[4],
                o[7], o[6],
                o[8], o[9], o[10], o[11], o[12], o[13], o[14], o[15],
            });
        }
    }
}