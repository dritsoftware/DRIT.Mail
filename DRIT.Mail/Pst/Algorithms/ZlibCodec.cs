namespace DRIT.Mail.Pst.Algorithms
{
    using System.IO;
    using System.IO.Compression;

    /// <summary>
    ///     Compresses data to a zlib stream (RFC 1950): the form in which the blocks of a Unicode 4K file are stored when
    ///     they are compressed. The standard library only has the raw deflate stream, so the two byte header and the Adler-32
    ///     checksum are added here.
    /// </summary>
    internal static class ZlibCodec
    {
        /// <summary>
        ///     Compresses the data; the result starts with the header <c>78 9C</c> (default compression), as the files of
        ///     Outlook do, and ends with the Adler-32 checksum of the data.
        /// </summary>
        internal static byte[] Compress(byte[] data)
        {
            using (var output = new MemoryStream(data.Length / 2 + 16))
            {
                output.WriteByte(0x78);
                output.WriteByte(0x9C);

                using (var deflate = new DeflateStream(output, CompressionMode.Compress, true))
                {
                    deflate.Write(data, 0, data.Length);
                }

                uint adler = Adler32(data);
                output.WriteByte((byte)(adler >> 24));
                output.WriteByte((byte)(adler >> 16));
                output.WriteByte((byte)(adler >> 8));
                output.WriteByte((byte)adler);
                return output.ToArray();
            }
        }

        internal static uint Adler32(byte[] data)
        {
            const uint modulus = 65521;
            uint a = 1;
            uint b = 0;
            foreach (byte value in data)
            {
                a = (a + value) % modulus;
                b = (b + a) % modulus;
            }

            return (b << 16) | a;
        }
    }
}
