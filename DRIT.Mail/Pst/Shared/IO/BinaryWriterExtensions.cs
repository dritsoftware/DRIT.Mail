using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.IO
{
    /// <summary>
    /// Provides binary writer extensions functionality.
    /// </summary>
    internal static class BinaryWriterExtensions
    {
       
        /// <summary>
        /// Writes the null terminated string.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        public static void WriteNullTerminatedString(this BinaryWriter writer, string value, Encoding encoding)
        {
            writer.Write(encoding.GetBytes(value));
            int byteCount = encoding.GetByteCount(new char[] { Convert.ToChar(0) });
            if (byteCount == 1)
            {
                writer.Write(Convert.ToByte(0));
            }
            if (byteCount == 2)
            {
                writer.Write(Convert.ToInt16(0));
            }
            if (byteCount == 4)
            {
                writer.Write(0);
            }
        }

        /// <summary>
        /// Writes the null terminated asciistring.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        /// <param name="value">The value to process.</param>
        public static void WriteNullTerminatedASCIIString(this BinaryWriter writer, string value)
        {
            writer.Write(Encoding.ASCII.GetBytes(value));
            writer.Write(Convert.ToByte(0));
        }
    }
}
