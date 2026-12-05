using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.IO
{
    /// <summary>
    /// Provides binary reader extensions functionality.
    /// </summary>
    internal static class BinaryReaderExtensions
    {
        private const int MaxNullTerminatedStringLength = 1024 * 1024;

        /// <summary>
        /// Reads the null terminated asciistring.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ReadNullTerminatedASCIIString(this byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                return reader.ReadNullTerminatedASCIIString();
            }
        }

        /// <summary>
        /// Reads the null terminated asciistring.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public static string ReadNullTerminatedASCIIString(this BinaryReader reader)
        {
            var result = new List<byte>();
            byte current = 0;

            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                current = reader.ReadByte();

                if (current == 0)
                {
                    break;
                }

                if (result.Count >= MaxNullTerminatedStringLength)
                {
                    throw new InvalidDataException(string.Format(
                        "Null-terminated ASCII string exceeds the maximum length of {0} bytes.",
                        MaxNullTerminatedStringLength));
                }

                result.Add(current);
            }
            return Encoding.ASCII.GetString(result.ToArray());
        }

        /// <summary>
        /// Reads the null terminated string.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="encoding">The encoding to use.</param>
        public static string ReadNullTerminatedString(this BinaryReader reader, Encoding encoding)
        {
            if (encoding.Equals(Encoding.ASCII))
            {
                return reader.ReadNullTerminatedASCIIString();
            }
            if (encoding.Equals(Encoding.Unicode))
            {
                return reader.ReadFirstNullTerminatedUnicodeString();
            }
            throw new NotSupportedException();
        }

        /// <summary>
        /// Reads the null terminated unicode strings.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="size">The size value.</param>
        public static string[] ReadNullTerminatedUnicodeStrings(this BinaryReader reader, int size)
        {
            if (size < 0 || size > MaxNullTerminatedStringLength)
            {
                throw new ArgumentOutOfRangeException(nameof(size),
                    string.Format("size must be between 0 and {0}, but was {1}.",
                        MaxNullTerminatedStringLength, size));
            }

            var resultItem = new List<byte>();
            var result = new List<string>();
            byte current = 0;

            while (reader.BaseStream.Position < reader.BaseStream.Length && current < size)
            {
                current = reader.ReadByte();

                if (current == 0)
                {
                    result.Add(Encoding.Unicode.GetString(resultItem.ToArray()));
                }
                else
                {
                    resultItem.Add(current);
                }

            }
            return result.ToArray();
        }

        /// <summary>
        /// Reads the first null terminated unicode string.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public static string ReadFirstNullTerminatedUnicodeString(this BinaryReader reader)
        {
            var list = new List<byte>();

            byte[] bytes;
            while (reader.BaseStream.Position != reader.BaseStream.Length)
            {
                if (list.Count >= MaxNullTerminatedStringLength)
                {
                    throw new InvalidDataException(string.Format(
                        "Null-terminated Unicode string exceeds the maximum length of {0} bytes.",
                        MaxNullTerminatedStringLength));
                }

                bytes = reader.ReadBytes(2);
                if (bytes.Length < 2)
                {
                    break;
                }
                if (bytes[0] == 0 && bytes[1] == 0)
                {
                    break;
                }

                list.AddRange(bytes);
            }

            string output = Encoding.Unicode.GetString(list.ToArray());

            return output;
        }
    }
}
