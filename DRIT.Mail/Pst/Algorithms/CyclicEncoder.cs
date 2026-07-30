namespace DRIT.Mail.Pst.Algorithms
{
    /// <summary>
    ///     Implements the NDB_CRYPT_CYCLIC encoding and decoding algorithm defined in [MS-PST] §5.2.
    ///     The key for each data block is derived from the low 32 bits of the block's BID value.
    /// </summary>
    internal static class CyclicEncoder
    {
        private static readonly byte[] table1Inv;
        private static readonly byte[] table2Inv;
        private static readonly byte[] table3Inv;

        static CyclicEncoder()
        {
            table1Inv = BuildInverse(PermutativeAndCyclicEncoding.table1);
            table2Inv = BuildInverse(PermutativeAndCyclicEncoding.table2);
            table3Inv = BuildInverse(PermutativeAndCyclicEncoding.table3);
        }

        private static byte[] BuildInverse(byte[] table)
        {
            var inv = new byte[256];
            for (int i = 0; i < 256; i++)
            {
                inv[table[i]] = (byte)i;
            }
            return inv;
        }

        /// <summary>
        ///     Encodes a data block in-place using the NDB_CRYPT_CYCLIC algorithm. [MS-PST] §5.2
        /// </summary>
        /// <param name="data">The plaintext bytes to encode. Modified in place.</param>
        /// <param name="key">The low 32 bits of the block BID used as the encryption key.</param>
        public static void Encode(byte[] data, uint key)
        {
            ushort w = (ushort)(key ^ (key >> 16));
            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];
                b = (byte)(b + (byte)w);
                b = PermutativeAndCyclicEncoding.table1[b];
                b = (byte)(b + (byte)(w >> 8));
                b = PermutativeAndCyclicEncoding.table2[b];
                b = (byte)(b - (byte)(w >> 8));
                b = PermutativeAndCyclicEncoding.table3[b];
                b = (byte)(b - (byte)w);
                data[i] = b;
                w = (ushort)(w + 1);
            }
        }

        /// <summary>
        ///     Decodes a data block in-place using the NDB_CRYPT_CYCLIC algorithm. [MS-PST] §5.2
        ///     This is the exact inverse of <see cref="Encode"/>.
        /// </summary>
        /// <param name="data">The ciphertext bytes to decode. Modified in place.</param>
        /// <param name="key">The low 32 bits of the block BID used as the decryption key.</param>
        public static void Decode(byte[] data, uint key)
        {
            ushort w = (ushort)(key ^ (key >> 16));
            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];
                b = (byte)(b + (byte)w);
                b = table3Inv[b];
                b = (byte)(b + (byte)(w >> 8));
                b = table2Inv[b];
                b = (byte)(b - (byte)(w >> 8));
                b = table1Inv[b];
                b = (byte)(b - (byte)w);
                data[i] = b;
                w = (ushort)(w + 1);
            }
        }
    }
}
