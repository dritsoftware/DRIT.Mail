using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads the sectors of a compound file.
    /// </summary>
    internal static class SectorReader
    {
        /// <summary>
        ///     Reads a sector. A last sector that the file ends in the middle of (writers leave it short) is completed with zeros,
        ///     as other readers do; a sector that starts beyond the end of the file is an error.
        /// </summary>
        /// <param name="stream">The stream of the file.</param>
        /// <param name="offset">The offset of the sector in the file.</param>
        /// <param name="size">The size of a sector.</param>
        internal static byte[] Read(Stream stream, long offset, int size)
        {
            if (offset < 0 || offset >= stream.Length)
                throw new CompoundException(
                    CompoundErrorCode.SectorOutOfRange,
                    "The sector at offset " + offset + " is not in the file, which has " + stream.Length + " bytes.");

            stream.Position = offset;
            var buffer = new byte[size];
            int read = 0;
            while (read < size)
            {
                int count = stream.Read(buffer, read, size - read);
                if (count <= 0)
                    break;
                read += count;
            }

            return buffer;
        }
    }
}
