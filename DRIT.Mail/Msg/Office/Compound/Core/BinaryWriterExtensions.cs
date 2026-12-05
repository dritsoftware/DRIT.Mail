using System;
using System.IO;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Binary writer primitives for compound file serialization.
    /// All multi-byte values are written in little-endian order per MS-CFB spec.
    /// </summary>
    internal static class BinaryWriterExtensions
    {
        /// <summary>
        /// Writes a 16-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteUInt16Le(this Stream stream, ushort value)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            stream.WriteByte((byte)(value & 0xFF));
            stream.WriteByte((byte)((value >> 8) & 0xFF));
        }

        /// <summary>
        /// Writes a 16-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteInt16Le(this Stream stream, short value)
            => stream.WriteUInt16Le((ushort)value);

        /// <summary>
        /// Writes a 32-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteUInt32Le(this Stream stream, uint value)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            stream.WriteByte((byte)(value & 0xFF));
            stream.WriteByte((byte)((value >> 8) & 0xFF));
            stream.WriteByte((byte)((value >> 16) & 0xFF));
            stream.WriteByte((byte)((value >> 24) & 0xFF));
        }

        /// <summary>
        /// Writes a 32-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteInt32Le(this Stream stream, int value)
            => stream.WriteUInt32Le((uint)value);

        /// <summary>
        /// Writes a 64-bit unsigned integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteUInt64Le(this Stream stream, ulong value)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            stream.WriteByte((byte)(value & 0xFF));
            stream.WriteByte((byte)((value >> 8) & 0xFF));
            stream.WriteByte((byte)((value >> 16) & 0xFF));
            stream.WriteByte((byte)((value >> 24) & 0xFF));
            stream.WriteByte((byte)((value >> 32) & 0xFF));
            stream.WriteByte((byte)((value >> 40) & 0xFF));
            stream.WriteByte((byte)((value >> 48) & 0xFF));
            stream.WriteByte((byte)((value >> 56) & 0xFF));
        }

        /// <summary>
        /// Writes a 64-bit signed integer in little-endian order.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteInt64Le(this Stream stream, long value)
            => stream.WriteUInt64Le((ulong)value);

        /// <summary>
        /// Writes a GUID in little-endian format (as stored in compound files).
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteGuidLe(this Stream stream, Guid value)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            byte[] guidBytes = value.ToByteArray();
            stream.Write(guidBytes, 0, guidBytes.Length);
        }
    }
}
