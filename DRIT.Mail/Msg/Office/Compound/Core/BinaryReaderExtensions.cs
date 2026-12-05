using System;
using System.IO;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Read-exact binary reader primitives for compound file parsing.
    /// All multi-byte values are read in little-endian order per MS-CFB spec.
    /// </summary>
    internal static class BinaryReaderExtensions
    {
        /// <summary>
        /// Reads exactly <paramref name="count"/> bytes from the stream.
        /// Throws <see cref="CompoundException"/> if insufficient data is available.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="count">The count value.</param>
        internal static byte[] ReadExact(this Stream stream, int count)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), count, "Count must be non-negative.");

            var buffer = new byte[count];
            int offset = 0;
            while (offset < count)
            {
                int read = stream.Read(buffer, offset, count - offset);
                if (read == 0)
                    throw new CompoundException(
                        CompoundErrorCode.UnexpectedEndOfData,
                        $"Unexpected end of stream: requested {count} bytes, but only {offset} were available.");
                offset += read;
            }
            return buffer;
        }

        /// <summary>
        /// Reads a 16-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static ushort ReadUInt16Le(this Stream stream)
        {
            var data = stream.ReadExact(2);
            return (ushort)(data[0] | (data[1] << 8));
        }

        /// <summary>
        /// Reads a 16-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static short ReadInt16Le(this Stream stream)
        {
            var data = stream.ReadExact(2);
            return (short)(data[0] | (data[1] << 8));
        }

        /// <summary>
        /// Reads a 32-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static uint ReadUInt32Le(this Stream stream)
        {
            var data = stream.ReadExact(4);
            return (uint)(data[0] | (data[1] << 8) | (data[2] << 16) | (data[3] << 24));
        }

        /// <summary>
        /// Reads a 32-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static int ReadInt32Le(this Stream stream)
        {
            var data = stream.ReadExact(4);
            return data[0] | (data[1] << 8) | (data[2] << 16) | (data[3] << 24);
        }

        /// <summary>
        /// Reads a 64-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static ulong ReadUInt64Le(this Stream stream)
        {
            var data = stream.ReadExact(8);
            return (ulong)data[0]
                 | ((ulong)data[1] << 8)
                 | ((ulong)data[2] << 16)
                 | ((ulong)data[3] << 24)
                 | ((ulong)data[4] << 32)
                 | ((ulong)data[5] << 40)
                 | ((ulong)data[6] << 48)
                 | ((ulong)data[7] << 56);
        }

        /// <summary>
        /// Reads a 64-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static long ReadInt64Le(this Stream stream)
        {
            var data = stream.ReadExact(8);
            return (long)((ulong)data[0]
                 | ((ulong)data[1] << 8)
                 | ((ulong)data[2] << 16)
                 | ((ulong)data[3] << 24)
                 | ((ulong)data[4] << 32)
                 | ((ulong)data[5] << 40)
                 | ((ulong)data[6] << 48)
                 | ((ulong)data[7] << 56));
        }

        /// <summary>
        /// Reads a GUID (16 bytes, little-endian format per MS-CFB).
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static Guid ReadGuidLe(this Stream stream)
        {
            var data = stream.ReadExact(16);
            int a = data[0] | (data[1] << 8) | (data[2] << 16) | (data[3] << 24);
            short b = (short)(data[4] | (data[5] << 8));
            short c = (short)(data[6] | (data[7] << 8));
            return new Guid(a, b, c, data[8], data[9], data[10], data[11], data[12], data[13], data[14], data[15]);
        }
    }
}
