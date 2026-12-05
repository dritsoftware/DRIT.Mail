namespace DRIT.Mail.Pst.Shared.Algorithms
{
    using System;
    using System.IO;

    /// <summary>
    /// Computes CRC-32 checksums as required by [MS-PST] §2.2.2.7 and §2.2.2.8.
    /// <para>
    /// Polynomial: 0xEDB88320 (IEEE 802.3 / CRC-32b, reflected).
    /// Initial value: 0x00000000. No final XOR.
    /// </para>
    /// <para>
    /// Uses a slicing-by-8 technique: eight lookup tables are derived at static
    /// initialisation and allow eight bytes to be folded into the running CRC per
    /// loop iteration, significantly reducing branch and memory overhead compared
    /// with a byte-at-a-time approach.
    /// </para>
    /// </summary>
    internal static class Crc32
    {
        private const uint Polynomial = 0xEDB88320u;
        private const int TableCount = 8;
        private const int TableSize = 256;

        // t[0] is the standard CRC-32 table (one byte at a time).
        // t[1..7] extend it for the slicing-by-8 algorithm.
        private static readonly uint[][] _tables = BuildTables();

        /// <summary>Computes the CRC-32 of <paramref name="data"/>.</summary>
        /// <param name="data">The data to process.</param>
        internal static uint Compute(byte[] data)
        {
            if (data == null) throw new ArgumentNullException("data");
            return ComputeCore(data, 0, data.Length);
        }

        /// <summary>Computes the CRC-32 of a slice of <paramref name="data"/>.</summary>
        /// <param name="data">The data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="count">The count value.</param>
        internal static uint Compute(byte[] data, int offset, int count)
        {
            if (data == null) throw new ArgumentNullException("data");
            if (offset < 0 || count < 0 || offset + count > data.Length)
                throw new ArgumentOutOfRangeException("count");
            return ComputeCore(data, offset, count);
        }

        /// <summary>
        /// Reads <paramref name="stream"/> from its current position to the end
        /// and computes its CRC-32.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static uint Compute(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException("stream");
            int remaining = checked((int)(stream.Length - stream.Position));
            byte[] buffer = new byte[remaining];
            int offset = 0;
            while (offset < remaining)
            {
                int read = stream.Read(buffer, offset, remaining - offset);
                if (read == 0) break;
                offset += read;
            }
            return ComputeCore(buffer, 0, offset);
        }

        private static uint ComputeCore(byte[] data, int offset, int count)
        {
            uint[][] t = _tables;
            uint crc = 0u;
            int i = offset;
            int slicedEnd = offset + (count / 8) * 8;

            while (i < slicedEnd)
            {
                uint lo = (uint)(data[i] | (data[i + 1] << 8) | (data[i + 2] << 16) | (data[i + 3] << 24));
                uint hi = (uint)(data[i + 4] | (data[i + 5] << 8) | (data[i + 6] << 16) | (data[i + 7] << 24));
                lo ^= crc;
                crc = t[7][lo & 0xFF]
                    ^ t[6][(lo >> 8) & 0xFF]
                    ^ t[5][(lo >> 16) & 0xFF]
                    ^ t[4][lo >> 24]
                    ^ t[3][hi & 0xFF]
                    ^ t[2][(hi >> 8) & 0xFF]
                    ^ t[1][(hi >> 16) & 0xFF]
                    ^ t[0][hi >> 24];
                i += 8;
            }

            int end = offset + count;
            while (i < end)
            {
                crc = t[0][(crc ^ data[i]) & 0xFF] ^ (crc >> 8);
                i++;
            }

            return crc;
        }

        private static uint[][] BuildTables()
        {
            uint[][] tables = new uint[TableCount][];
            for (int i = 0; i < TableCount; i++)
                tables[i] = new uint[TableSize];

            for (int i = 0; i < TableSize; i++)
            {
                uint crc = (uint)i;
                for (int bit = 0; bit < 8; bit++)
                    crc = (crc & 1u) == 0u ? crc >> 1 : (crc >> 1) ^ Polynomial;
                tables[0][i] = crc;
            }

            for (int tableIndex = 1; tableIndex < TableCount; tableIndex++)
                for (int i = 0; i < TableSize; i++)
                    tables[tableIndex][i] = (tables[tableIndex - 1][i] >> 8)
                                          ^ tables[0][tables[tableIndex - 1][i] & 0xFF];

            return tables;
        }
    }
}
